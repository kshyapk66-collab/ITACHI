---
name: video-shotcraft
description: This skill should be used when the user asks to "make a product promo video", "make a cinematic promo for my app/website", "use the Ink Press template", "make a video from my product's screenshots", "add a shot effect to a video", "sync cuts to the music beat", "find or align sound effects for a product video", or "export a promo to JianYing/CapCut". Covers the full production pipeline: real page capture, visual direction from the product's own design tokens, storyboarding with 124 shot recipe cards, Remotion rendering, beat sync, sound design, and final QA. Distinct from Hyperframes (HTML-to-video renderer) and from iart short-form skills (retention grammar for Reels/Shorts) — shotcraft is the cinematic product-promo method, built on real screenshots, not AI footage.
version: 0.1.0
---

# Video-Shotcraft — Cinematic Product Promos

Make a cinematic product video from a real product — real screenshots, drawn by code (Remotion), sharp, on-brand, fully editable. No AI-generated footage. The method is a library of 124 shot recipe cards (each with tuned demo source code and a motion preview), one proven full promo template (Ink Press), reusable components, a Freesound SFX workflow, and a 6-stage pipeline with QA throughout.

Source: [Vincentwei1021/video-shotcraft](https://github.com/Vincentwei1021/video-shotcraft) (19k stars, Apache-2.0). Local copy: `~/workspace/video-shotcraft/`. Shot index: `references/shots-index.md` in this skill folder. Gallery (let the user pick shots visually): https://vincentwei1021.github.io/video-shotcraft/library.html

## When to use

- A full product promo (Stream Bot, Video Creator, Care Studio, any app/website).
- Reproducing the Ink Press template with a different product.
- One single shot/effect inside another video (pick a card, adapt its demo code).
- Sound-only work on an existing video: finding, adding, replacing, or aligning SFX (read `sound-design` section only — no need to redo the whole pipeline).
- Exporting a finished promo to JianYing (CapCut draft) for hand-editing, or publishing to social platforms (only when the user asks).

## Three modes — pick one first

Never start capturing, storyboarding, or writing video code before the mode is settled.

1. **Template (Ink Press)** — the user wants something that looks like the template film. Read `template/TEMPLATE.md` in the repo and follow its replace-the-product flow: swap screenshots, copy, and brand info into the existing shot structure.
2. **Free creation (autonomous — DEFAULT for this user)** — the user wants a new style and lets the agent decide. Read `references/pipeline.md` in the repo and run stages 0–7 continuously. Do not pause for confirmation at each stage; record the key decisions and keep going. The user is non-technical and wants the work done for him — this is his mode unless he says otherwise.
3. **Co-creation (guided)** — the user wants to approve key decisions. Read `references/guided-free-creation.md`: confirm product brief, decisions, visual direction, shot mapping, and final storyboard (1–3 questions per round), then continue from pipeline stage 4.

If the user gave a project path, URL, screen recording, or screenshots but hasn't picked a mode: do one minimal read-only product check (positioning, main features, page visuals, presentable state, data risks), then present the three modes with a recommendation and ask: "Based on this check, I recommend ×× mode. Shall I continue with it?" If the user names the Ink Press template, that IS the mode — don't ask again. If the user names specific shot cards, those are constraints, not a mode — still ask free vs co-creation for a full promo.

## Core principles (the eight rules that decide quality)

1. **Real screenshots for real pages.** To show an existing product, start a local dev server and capture the real page with a headless browser: full-page 2x texture + per-element cutouts + a `layout.json` coordinate table. Hand-built UI is only for non-replica scenes (abstract openings, brand beats, standalone components) — and only if it reaches publish-grade quality and the viewer can instantly tell what it is. Public demo data only after the brief confirms it; customer, personal, internal, key, or live data must be fictionalised, anonymised, or frozen before capture.
2. **The visual language grows out of the product.** Before any styleframe, extract the product's own design tokens — font family/weights/sizes, line-height, grid/spacing/alignment, corner radius, background/surface/text/accent/status colours, gradients, materials — and write them into the design spec. Every title, caption, number, layout, transition, particle, and glow in the film reuses those tokens. Template/shot-card routes inherit only the shot structure, motion grammar, rhythm, and tuned parameters; fonts, layout, colours, and materials get re-skinned to the target product.
3. **Cinematic comes from camera, light, rhythm, and sound — not flashy animation.** What keeps getting approved: one hero with a complete action arc (spotlight → push-in → hover → settle), acceleration driven by a physical metaphor (dealing cards), a tilted orbit close-up, and the riser → impact → sparkle sound phrase. Batch entrances rely on the motion itself, never on per-element glints — mass glow is cheap; one high-quality light effect is fine.
4. **One effect per shot; let key information breathe.** One animation technique is the star of a shot, and a technique is the lead only once per film. Repeat shots and repeat taglines are deleted. Rhythm is one-directional: every piece of feedback ever pointed to "slower / hold longer", never "too slow". Brand wordmark hold ≥1s after it lands, 0.5s stillness after a batch move, opening hero action ≥3s. Budget hold/rest frames into the timeline up front.
5. **If there is strong-rhythm BGM, every cut and move lands on the beat.** Before storyboarding, analyse the rhythm (librosa grid fit for true BPM/phase + kick/snare/hihat classification). Write the timeline in beat numbers (`beatF(n)`), nail sparse accents to real transients not grid interpolations, and back-test cut error ≤3 frames after render. Full-frame beat impacts (whole-screen pump/shake/flash) are ≤3 per film. See "Beat sync" below.
6. **Use a shot card only by reading its exact demo code.** Validate the card name + style-key against `gallery/api/library.json`, read the card in full, then read the exact demo TSX it points to. The card gives semantics and a parameter table; the tuned demo source is the truth (easing, timing ratios, unmask moments, known-pitfall workarounds). Adapting is allowed, but never downgrade a parameter the card marks as a known pitfall. Writing from the card name alone throws away all the tuning.
7. **Cheap confirmations first (co-creation) / same judgement as execution notes (free creation).** Brief → decisions → visual direction → styleframe → shot mapping → storyboard, in that order. Never enter per-shot implementation before the direction is settled.
8. **QA runs through the whole job + an independent final review.** From stage 5, every shot ends with a `npx remotion still` frame check; after every change, re-render the whole film and watch extracted frames. Before delivery, a clean-context subagent does the final review against `references/final-review.md` + `references/aesthetic-rules.md`, with frame-number evidence per finding. The maker never does their own first check. Deterministic rendering throughout: no `Date.now()` / `Math.random()` — all pseudo-randomness from a fixed seed (mulberry32/hash, seed derived from index).

## The pipeline (free creation, stages 0–7)

| Stage | Job | Output |
|---|---|---|
| 0. Product understanding | Read-only check of the product: positioning, features, page state, visual tokens, how it starts, data risks. Record hard constraints (purpose, audience, selling points, must-show features, duration/aspect/language, audio, data). | Product brief; requirements → execution decision table |
| 1. Visual direction + styleframe | At most 3 written directions, each with motion-character tokens (see brand → motion table below). Pick one, write it in the spec. Build a pure HTML/CSS styleframe page (2–3 static 1920×1080 key frames), screenshot it with Playwright/Puppeteer to verify fonts, palette, materials, composition. No video render, no Remotion code yet. | Styleframe; colour/font/light tokens + motion tokens |
| 2. Feature → shot mapping | List every must-show feature, map each to a shot card. Scan all cards' frontmatter by purpose/energy/duration/limits/page state; pick a first choice + backup per feature. Read the chosen cards in full + their demo source. One technique = one lead per film. | Feature → shot map; card names, variants, demo source |
| 3. Storyboard + go-ahead | Check `references/sequences/` for a usable arc template first. Arrange low-energy open → feature beats alternating with breathing spots → high-energy close. With BGM: anchor every shot boundary to beat numbers; strongest hits get the 2–3 big slams. Write the full board: order, duration, feature, page state, card + variant, main action, asset source, captions, transitions, SFX. Reserve hold frames (wordmark ≥1s, batch end 0.5s, opening ≥3s). | Design spec (tokens + board); frame-level timeline |
| 4. Final capture | Start the product's dev server (desktop products: window capture tool, same three outputs). Copy `assets/scripts/capture-template.mjs`, set BASE_URL + selectors, run once: full-page 2x screenshot (viewport 1920×1080, deviceScaleFactor 2, wait `document.fonts.ready` + 600ms, +1.5–2s for live data), per-element cutouts (transparent backgrounds for floating pieces; empty backplate where a card must fly into an empty board), `layout.json` with every element's `{x,y,w,h}` bbox + each page's `pageH`. | `public/textures/` + `layout.json` + re-runnable capture script |
| 5. Per-shot build | Needs a working Remotion project (30fps, 1920×1080, `src/index.ts` registers the Composition; new project: `npx create-video@latest`, then copy `assets/lib/` components in; template route starts from `template/`). Per shot: validate card → read card → read exact demo TSX → copy the matching `assets/lib/` component. `PageCam` is the foundation of every real-page shot (full-page texture + keyframed 2.5D camera + page-space overlays, children positioned in page CSS px, same coordinate system as `layout.json`). After each shot: `npx remotion still` at 2 fixed QA frames, eyeball composition/artefacts/text sharpness, archive frames in `out/qa/`. After every change: full render + ffmpeg frame extraction to re-watch. Write `src/workbench.ts` (single source of truth `SHOTS`; captions/SFX/transitions derived from it) so the delivered film can be opened in the visual workbench. | Per-shot commits; `out/qa/` stills; full-film mp4 each round |
| 6. Sound design | Only after the picture timeline is locked. Read `references/sound-design.md` + `references/sfx-sourcing.md`; search Freesound per action/material/duration/timbre, download with `assets/scripts/sfx-source.py get` into `public/audio/sfx/`, verify each licence, save `audio-manifest.json` + `FREESOUND-CREDITS.md`. BGM: user's track, or a bundled备选 from `assets/audio/bgm/` (check `assets/audio/ATTRIBUTION.md`). Deliver two versions from the same timeline via the `bgm` inputProp: with BGM + without BGM (SFX kept). | Sounded film; SFX frame table; licences + credits |
| 7. Independent final review + delivery | Render the latest film (+ no-BGM version if applicable), extract all key frames with ffmpeg. A clean-context subagent reviews against `final-review.md` + `aesthetic-rules.md` with frame evidence. Fix in small loops (plan/storyboard → stage 3, picture → stage 5, sound → stage 6) until the checklist passes, then final render. After delivery, open the motion workbench (`node workbench/scripts/open.mjs <project>` → http://localhost:5198) and tell the user the film is split into tracks they can tweak visually. | Review report + final film (both versions) |

**Brand → motion tokens** (derive easing/duration from the brand, don't guess): professional/trusted (fintech/enterprise/B2B) ~21f, bezier(0,0,0.2,1), no overshoot; premium/luxury ~48f, bezier(0.4,0,0.6,1), overshoot ≤1.02; energetic/bold (sports/games/startup) ~18f, bezier(0.16,1,0.3,1), overshoot 1.12, squash 0.25; playful (consumer/social) ~27f, bezier(0.34,1.56,0.64,1), overshoot 1.08; calm/caring (health/education) ~42f, ease-in-out, no overshoot; friendly (small business/community) ~26f, bezier(0.25,0.46,0.45,0.94), overshoot 1.04. One brand = one motion voice across entrances, transitions, and holds.

## Shot library — how to pick

124 cards in 10 categories (full index: `references/shots-index.md` in this skill folder):

| Category | Count | What it's for |
|---|---|---|
| opening | 11 | First shots: brand reveals, hero spotlights, space/3D opens |
| ui-entrance | 21 | UI elements arriving: card stacks, deal-ins, walls, carousels, fly-ins |
| typography | 22 | Title/caption moves: typewriter, glitch, gradient sweeps, word relays |
| camera | 10 | Camera grammar: crash zooms, orbits, 3D flights, bullet-time |
| transition | 15 | Seams between shots: wipes, flips, iris, mosaic, hidden cuts |
| effects | 15 | Atmosphere: aurora, glow flylines, spotlight sweeps, scan brackets |
| interaction | 11 | Simulated interaction: typing, clicks, pickers, voice waveforms, theme switch |
| rhythm | 8 | Beat-driven: hard cuts, step lists, quad splits, speed ramps |
| data | 5 | Numbers that move: live charts, gauges, before/after sliders, timelines |
| outro | 6 | Closes: logo lockups, group-photo launches, UI strip-aways |

Pick by the energy curve, not by favourites: scan every card's frontmatter (purpose, energy, duration, limits, required page state), choose first + backup per feature, and read the chosen card in full before building. Cards flagged "reference only, needs custom implementation" are used only when the user explicitly names them; cards flagged "no preview" must never be claimed as replicated from a motion sample.

**Best fits for a Stream Bot / streamer-tool promo** (from the cards): `spotlight-hero-card` (single-hero opening — the bot's dashboard as the one hero), `type-and-filter` (search/filter demo at real human speed), `deck-deal-flyin` (deal the feature cards into a grid), `cursor-flyover` (guided tour of four dashboard zones with a cursor as guide), `chip-grid-single-select-blackout` (plan picker Basic/Pro/Premium), `voice-waveform-live` (live-chat / voice moment), `outro-group-photo-launch` (all features fly in around the wordmark for the close), `crash-zoom-punch` (point at one feature), `before-after-slider-scrub` (with-bot vs without-bot comparison).

## Beat sync (when the user has picked music)

1. **Analyse first, storyboard second.** `uv run --with librosa --with scipy --python 3.11` a one-off script: `librosa.beat.beat_track` (tightness 400), then least-squares fit the beat times to a straight line `t_i = t0 + i·T` for true BPM + phase — never trust the tempo scalar (measured 129.2 vs true 131.97). Accept if residuals ≤ ±15ms. Check half/double tempo ambiguity (kick should land mostly on integer beats) and score 0.5x/1x/2x candidates by transient coverage. For vocal/bass-heavy tracks, separate the drum stem first (`librosa.effects.hpss`, or Demucs `--two-stems=drums`).
2. **Classify hits:** kick 40–160 Hz (impacts/slams), snare 150–500 Hz + 1–3 kHz (replacements/flash cuts), hihat 6–14 kHz (micro-motion density). Record hits as `{t, strength, class}`. The hit list is a candidate pool, not a trigger list — a strong tech-house kick hits nearly every beat; only the 2–3 strongest hits get full-frame slams.
3. **Write the timeline in beats, not frames:** `beatF(n)` converts beat → frame; shot boundaries are `beatF(integer)`; sparse accents nail real transients, not grid interpolations; the final freeze nails the last real transient + RMS silence check. Full-frame impacts: ≤3 per film, ≥16 beats apart, each on a strongest-hit beat. One technique's internal multi-flash counts as one use.
4. **Back-test after render:** extract the audio from the rendered mp4 (`ffmpeg -i out/promo.mp4 -vn -acodec pcm_s16le`), re-run the grid fit on the rendered audio, and compare designed cut frames vs measured beats. Pass ≤3f (ideal ≤1.5f). A uniform same-direction offset means a render-chain audio offset — measure it once by normalised cross-correlation and put it in one constant (`OUTPUT_AUDIO_OFFSET_SEC`), never hand-edit individual cut frames. 30fps quantisation alone is ±16.7ms — don't claim sub-5ms visual precision at 30fps.

## Sound design

- **SFX vocabulary (product-promo genre, not game sounds):** whoosh (camera moves), impact (landings), riser (build-ups), sparkle (light), transition (seams). Real-world foley for real actions (typing = keyboard sound, click = mechanical switch, glass/paper = real material). Banned: synth plucks/bleeps, cartoon bounces, game-over scales — that's the *timbre*, not the action; a real click still gets its real sound.
- **BGM:** strong-beat electronic base (tech-house style). Candidates must be auditioned inside the finished film, never chosen by listening alone. Volumes are multipliers, not loudness targets — check clipping and masking after mixing. Fade in/out with `interpolate`; duck under narration.
- **SFX table:** one central `{ from, src, volume }[]` table, every entry annotated with its action; `from` written as `SHOTS.<shot>.from + offset` or `beatF(n)` — never bare absolute frame numbers. Anti-machine-gun for repeats: alternate two samples, volume ladder down (e.g. 0.40→0.25), intervals accelerating with the animation. >5s samples get explicit `durationInFrames`.
- **Audio alignment (hard rule):** `Sequence.from = target peak frame − source peak lag − output audio offset`. The output offset comes from the render chain (AAC encoder priming, 48kHz ≈ 2048 samples ≈ 1.28f @30fps — measured per pipeline: click 2032 samples, impact 2066 samples in the reference film). Measure it per pipeline by cross-correlating 2–3 sharp SFX against the rendered audio; record it with the pipeline (Remotion version + codec + sample rate + container) — it does not transfer across pipelines. Source peak lag is measured per file (energy envelope). First ~2 frames of the film can't be fully compensated — don't put a heavy accent there.
- **Sources:** Freesound only for new SFX (default CC0, CC BY with attribution when allowed; verify each detail page; the download is an MP3 preview, never label it lossless). No shared local SFX library. Template's historical audio is for running the template as-is only.

## Aesthetic rules (condensed checklist — full list in the repo's `references/aesthetic-rules.md`)

- **Rhythm:** key info holds ≥1s after landing; speed comes from acceleration, never constant speed; slower is always safer than faster (opening hero arc ≥3s; interactions at real human speed); full-frame beat impacts ≤3 per film.
- **Quality/camera/composition:** real screenshots for real pages; 3D UI textures rasterised at 2–4x native size (CSS `zoom`, not transform scale) so text stays sharp — blur means check the texture chain first, never the camera; no handheld shake in bright UI promos; glints never mass-sent and always clipped inside border radius; one hero in the opening; dense-info shots stay head-on; fly-in elements must land in a real layout slot, never hover; document mock content must be publication-grade (real density, full layout, sidebars included); readable text ≥56px effective height for captions, ≥32px for secondary text (measure rendered pixels, not fontSize).
- **Sound:** genre-matched (see above); SFX frame-nailed and re-nailed after any timeline change; foley over decoration; compensate both audio offsets.
- **Copy:** rewrite all copy against the final picture; no silent animation stretch longer than 3s without a caption; slogans name the team + feature + concrete benefit, no abstract metaphors; 3D annotations live in the same 3D space as the scene.
- **Process:** render + inspect your own frames before the user ever sees them; break reference footage into a technique list and adopt per-shot, never as a global style; vague feedback gets clarified before acting; a wrong change is reverted with a clean commit, never patched over; every feature on the checklist gets a shot, one technique leads once, duplicates are deleted.

## Deliver & verify

- Per shot: `npx remotion still` at 2 fixed QA frames, eyeball, archive in `out/qa/`.
- Per round: full render, ffmpeg frame extraction, re-watch the whole film.
- Before delivery: independent clean-context subagent review (final-review + aesthetic-rules checklists, frame-number evidence). Fix in small loops until it passes.
- Deliver the film (with-BGM + no-BGM versions when BGM is used), then open the workbench (`node workbench/scripts/open.mjs <project>` → http://localhost:5198) so the user can tweak copy/colours/sizes/positions/speed visually and re-export.
- Offer (once each, in this order, and stop if declined): ① a voluntary @mention of the skill author when publishing; ② submitting the film to the showcase page; ③ a JianYing export for hand-editing in the editor. Publish to social platforms only when the user asks — then read `references/publish-upload-post.md` (dry-run first, run the publish command once, never re-run on unknown/timeout — query status instead).

## Limits — know them before promising

- **Template is 1920×1080, 30fps, landscape.** There is no native 9:16 composition. A vertical short is a new composition (Remotion allows any size), but the shot cards are designed and positioned for landscape — adapting to 9:16 is real rework, not a config flip. For TikTok/Reels/Shorts, say this plainly up front.
- **Needs:** Node.js 22+, npm, ffmpeg/ffprobe. Page capture needs Puppeteer (installed on demand by the capture script). BGM beat analysis needs `uv` + librosa/scipy (one-off script). JianYing export needs a venv + `pyJianYingDraft`.
- **Remotion licence is separate from the skill (Apache-2.0):** free for personal use and small teams; companies may need a paid licence — confirm before commercial use.
- **Linux/headless notes (from the repo):** on low-core machines pass `--concurrency=1`; recent Chrome dropped old headless mode — use a `chrome-headless-shell` binary, not system Chromium; if the headless-shell CDN is blocked, pass `--browser-executable=<local path>`.
- **Sibling skill:** video-talkcraft (same author) is the narration-video skill — script + voiceover in, motion beats locked to the voice. Use shotcraft for product promos, talkcraft for narration-led videos.
