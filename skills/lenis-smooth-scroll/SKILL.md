# Lenis Smooth Scroll

## What it is

Lenis (darkroomengineering/lenis, MIT, v1.3.x) is a small, dependency-free smooth-scroll library. It wraps the browser's native scroll — the page still scrolls for real, so `position: sticky`, anchor links, and accessibility keep working — but wheel input is eased into a buttery glide instead of a hard jump. It is the standard smooth-scroll companion to GSAP ScrollTrigger, but it works perfectly well on its own with no GSAP at all.

**Use this skill when:** a page should feel smooth and premium when scrolling (landing pages, long content pages, the Mission Control website, GSeven redesign, strategy/library pages). **Do not use it for:** map panning or zooming (Leaflet handles that itself — Lenis only smooths page scroll), or inside an iframe.

**Overlap note:** `iart-gsap-web` already covers the Lenis + GSAP ScrollTrigger sync wiring in depth (`references/scrolltrigger-lenis.md`). This skill covers Lenis *standalone* (vanilla, no GSAP) — installation, the feel controls, the scrollTo API, and the limits. If the page uses GSAP ScrollTrigger, follow the iart reference for the wiring and come back here only for feel tuning and the API.

## Install (vanilla, no build step)

His web artifacts are plain HTML/JS, so the CDN script tag is the normal route:

```html
<link rel="stylesheet" href="https://unpkg.com/lenis@1.3.27/dist/lenis.css">
<script src="https://unpkg.com/lenis@1.3.27/dist/lenis.min.js"></script>
```

With a bundler instead:

```bash
npm i lenis
```

```js
import Lenis from 'lenis'
import 'lenis/dist/lenis.css'
```

Include the CSS — without it, stopping the scroll and the `data-lenis-prevent` regions misbehave.

## Minimal setup

```js
const lenis = new Lenis({
  autoRaf: true,   // Lenis runs its own requestAnimationFrame loop
});

// Optional: react to scroll
lenis.on('scroll', (e) => {
  // e is the Lenis instance: e.velocity, e.progress, e.direction, e.animatedScroll
});
```

One-line no-code version (drops straight into any page, handles anchors, modals, nested scroll):

```html
<script>new Lenis({ autoRaf: true, autoToggle: true, anchors: true, allowNestedScroll: true, naiveDimensions: true, stopInertiaOnNavigate: true })</script>
```

If you do NOT use `autoRaf`, you must drive it yourself — one loop, every frame:

```js
const lenis = new Lenis();
function raf(time) {
  lenis.raf(time);
  requestAnimationFrame(raf);
}
requestAnimationFrame(raf);
```

Never run both `autoRaf: true` and your own rAF loop — that double-drives it and causes jitter.

## The feel controls (what makes it smooth)

There are two ways to shape the glide. Pick ONE — they are mutually exclusive.

| Control | Default | What it does |
|---|---|---|
| `lerp` | `0.1` | Linear interpolation per frame (0–1). Lower = heavier, slower, more glide. `0.1` is the default; `0.07–0.09` feels heavier/luxurious, `0.12–0.15` feels snappier. When `lerp` is set, `duration` and `easing` are ignored. |
| `duration` | `1.2` (s) | How long a scroll animation takes. Only used when `lerp` is NOT set. |
| `easing` | expo-out | Easing function for `duration` mode. Only used when `lerp` is NOT set. Any function from easings.net works. |

Recommended starting point for a premium feel:

```js
const lenis = new Lenis({
  autoRaf: true,
  lerp: 0.08,            // heavy, gliding feel
  wheelMultiplier: 1,    // >1 = faster wheel response, <1 = slower
  touchMultiplier: 1,    // touch drag sensitivity
  smoothWheel: true,     // smooth wheel input (default true)
});
```

Other useful options:

| Option | Default | Notes |
|---|---|---|
| `smoothWheel` | `true` | Smooth wheel-initiated scroll. |
| `syncTouch` | `false` | Mimic touch scroll while keeping scroll sync (for WebGL/parallax). Can be unstable on iOS < 16. Leave off unless you need scroll sync on touch. |
| `syncTouchLerp` | `0.075` | Lerp used during `syncTouch` inertia. |
| `touchInertiaExponent` | `1.7` | Strength of `syncTouch` inertia. |
| `anchors` | `false` | `true` = smooth-scroll to anchor links when clicked. Accepts scrollTo options too. |
| `allowNestedScroll` | `false` | Lets nested scrollable elements scroll natively. Simple, but checks the DOM tree on every scroll event — can cost performance. Prefer `data-lenis-prevent` on the specific element. |
| `overscroll` | `true` | Like CSS `overscroll-behavior`. |
| `respectReducedMotion` | `true` | Honors `prefers-reduced-motion`: smoothing off, programmatic scrolls instant. Leave it on — matches the project's reduced-motion rule. |
| `orientation` | `'vertical'` | `'vertical'` or `'horizontal'`. |
| `gestureOrientation` | `'vertical'` | `'vertical'`, `'horizontal'`, or `'both'`. |
| `infinite` | `false` | Infinite scrolling (needs `syncTouch: true` on touch). |
| `wrapper` / `content` | `window` / `document.documentElement` | Scroll a specific container instead of the page. |

## API you will actually use

```js
// Scroll to a target: number (px), selector, keyword, or element
lenis.scrollTo('#pricing', { offset: -80, duration: 1.4 });
lenis.scrollTo(0);                       // back to top
lenis.scrollTo(element, { lerp: 0.05, onComplete: () => console.log('arrived') });

// Freeze / resume scrolling (e.g. while a modal or menu is open)
lenis.stop();
lenis.start();

// Clean up (SPA / page teardown)
lenis.destroy();
lenis.resize();   // after layout changes, if autoResize is off
```

`scrollTo` options: `offset`, `lerp`, `duration`, `easing`, `immediate` (jump, ignore smoothing), `lock` (block user scroll until arrived), `force` (reach target even if stopped), `onComplete`, `userData`.

Useful live properties on the instance (read inside the `scroll` event):

| Property | Meaning |
|---|---|
| `velocity` | Current scroll velocity — drive velocity-based effects (skew, parallax speed, header hide). |
| `progress` | Scroll progress `0` → `1` — drive progress bars and scroll-linked UI. |
| `direction` | `1` = scrolling down, `-1` = up. |
| `animatedScroll` / `actualScroll` | Smoothed position vs native browser position. |
| `isScrolling` | `false`, `'smooth'`, or `'native'`. |
| `isStopped` | Whether scrolling is paused. |
| `limit` | Maximum scroll value. |

Events: `scroll` (fires with the instance) and `virtual-scroll` (`{ deltaX, deltaY, event }` — raw input before smoothing).

## Recipes

### Scroll progress bar

```js
lenis.on('scroll', (e) => {
  document.querySelector('.progress').style.transform = `scaleX(${e.progress})`;
});
```

### Hide header on scroll down, show on scroll up

```js
lenis.on('scroll', (e) => {
  document.querySelector('header').classList.toggle('hidden', e.direction === 1 && e.velocity > 2);
});
```

### Anchor links that glide instead of jump

```js
new Lenis({ autoRaf: true, anchors: { offset: -80 } });
```

Or route clicks manually:

```js
document.querySelectorAll('a[href^="#"]').forEach((a) => {
  a.addEventListener('click', (e) => {
    const id = a.getAttribute('href');
    if (id.length > 1) {
      e.preventDefault();
      lenis.scrollTo(id, { offset: -80 });
    }
  });
});
```

### A region that must scroll natively (modal, code block, map panel)

```html
<div data-lenis-prevent>scrollable content</div>
```

Also available: `data-lenis-prevent-wheel`, `data-lenis-prevent-touch`, `data-lenis-prevent-vertical`, `data-lenis-prevent-horizontal`. Or in JS: `prevent: (node) => node.id === 'modal'`.

### Pairing with GSAP ScrollTrigger

Do NOT add a standalone rAF loop. Drive Lenis from GSAP's ticker — the full wiring, the `* 1000` seconds→milliseconds conversion, `lagSmoothing(0)`, and the debugging checklist are in `iart-gsap-web/references/scrolltrigger-lenis.md`. The short version:

```js
lenis.on('scroll', ScrollTrigger.update);
gsap.ticker.add((time) => lenis.raf(time * 1000));
gsap.ticker.lagSmoothing(0);
```

## Limits — read before promising smoothness

- **Lenis does not raise frame rate.** It eases scroll position through `requestAnimationFrame`; the actual fps is capped by the browser and display. Safari caps rAF at 60fps, and 30fps in low-power mode. A "220fps smooth" feel is not something Lenis (or any library) can guarantee — what it delivers is a smooth *glide*, not a higher frame rate. The real smoothness wins are GPU-only animation (transform + opacity), cheap frames, and no layout thrash.
- **Page scroll only.** It does nothing for map panning/zooming (Leaflet), canvas drag, or any non-scroll motion. On the Team Tactics board — a full-screen map with almost no page scroll — Lenis has nothing to smooth. It belongs on scrolling pages (landing, library, strategy pages), not on the board.
- **Touch is native by default.** On touch devices Lenis leaves scrolling to the OS unless `syncTouch` is on; `syncTouch` can be unstable on iOS < 16.
- **No CSS scroll-snap support** — use the separate `lenis/snap` package if snapping is needed.
- **Iframes** don't forward wheel events, so smooth scroll stops working over an iframe.
- **`position: fixed` can lag** on pre-M1 macOS Safari.
- **It is a dependency.** One more script (~a few KB, zero runtime deps) on every page that uses it. For a single landing page the no-code one-liner is the cheapest way to try it.
- **Reduced motion is honored by default** — good, and required by the project's own rules. Never turn `respectReducedMotion` off.

## When to use it for his work

- **Yes:** Mission Control website, GSeven redesign, any long scrolling page where the scroll feel is part of the premium impression. Pair with the `cds-lightweight-3d-effects` and Magic UI recipes already saved.
- **No:** the 4LE Team Tactics board itself (full-screen Leaflet map — no page scroll to smooth), the Tkinter Stream Bot app, video/shorts work.
- **Try first, cheap:** the no-code one-liner on a landing page. If the glide feels right, keep it; if the page barely scrolls, remove it — it adds nothing there.
