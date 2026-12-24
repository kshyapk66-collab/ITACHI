---
name: effekseer-vfx
description: This skill should be used when the user asks to "make a game VFX effect", "create a hit/slash/projectile/explosion/beam/charge/shield/heal effect", "build Effekseer effects for Godot or Unity", "make a video flipbook effect", "make a kaiju-scale effect", "review or iterate on a game effect", or "set up a VFX library for a Godot/Unity game". Covers authoring real-time game VFX as code — brief, textures, Python recipe, EffekseerCore build, Godot filmstrip review, fix-one-thing iteration, and independent review — plus video-flipbook and Unity URP paths.
version: 0.1.0
---

# Effekseer VFX

Make game effects the way a VFX artist iterates, but in code: **brief → textures → recipe → EffekseerCore build → real Godot filmstrip → look → fix one thing → repeat → independent review**.

> Source: [kanaworksai-hue/effekseer-vfx-skill](https://github.com/kanaworksai-hue/effekseer-vfx-skill) (MIT, v0.3.0, Effekseer 1.80, Godot 4, Unity 6 URP). Full references live in `~/workspace/effekseer-vfx-skill/skills/effekseer-vfx/` — `SKILL.md` plus `references/` (craft, design, layering, timing, skeletons, primitives, engine-conventions, examples, review, video-flipbook, godot, scale, sequence, stylized, realism, cases). This skill distills the workflow, craft rules, primitives and review loop; read the upstream references for the full detail when building a real effect.

## When to use

- A new game effect: hit, slash, projectile + impact, explosion, beam, charge, shield, heal, buff, aura, boss skill, kaiju/giant-scale effect.
- Combos/finishers: several effects on the beats of one character animation (sequence, blockout → detail → polish).
- Video flipbooks: continuous shape change a primitive cannot draw (water column rising and collapsing, fire boiling into smoke, looping orb).
- Unity element skills (URP): flipbook sheets played as data-driven skills with projectile / instant-bolt / ground-eruption delivery.
- Iterating an existing effect: one problem class per round, judged on the real Godot filmstrip, never on flags alone.

## First run in a project

Every command is `sh <skill>/scripts/vfx [--project <game project>] <command> ...` and prints one JSON object (progress on stderr). On Windows outside Git Bash use `<skill>\scripts\vfx.cmd`; `setup.ps1` for setup.

1. `vfx doctor` — reports `modes` (`authoring`, `build`, `render`) and the exact `next` steps. If it says a `vfx/` folder exists that `vfx init` did not create, confirm with the user that this is the game project before initializing.
2. **Ask the user first before downloading.** `sh <skill>/scripts/setup.sh` (macOS ARM64 / Windows x64; `--authoring-only` on Linux) installs the toolchain into `~/.cache/effekseer-vfx` (~250 MB; first `vfx init` downloads the official Effekseer Godot plugin, ~34 MB). Needs Python 3.11+ or uv. Godot 4 (Forward+) must be installed by the user; set `GODOT` if it is not on `PATH`.
3. `vfx init` creates `vfx/` (Godot Lab, materials, math textures, official plugin). It never overwrites existing files unless `--update-templates`.
4. Optional: `vfx examples add <name>` — pairs `fire`, `ice`, `poison`, `dark`, singles `hit`, `slash`, `charge`, `shield`, `heal`, set `kaiju`, or `all`.

`vfx review`, `preview` and `showcase` open a Godot window on the user's desktop — run them outside any sandbox with the user's approval, or give the user the exact command. A review that stops with "rendered no frame" most likely could not open its window.

**Without build/render mode** you can still write briefs, recipes and textures and run `lint`, but you cannot judge the look. Report the work as **not compiled and not render-verified**; never claim an effect improved.

## Making or changing one effect

1. **Read before writing.** Always read `craft`, `design`, `layering`, `timing`, `skeletons`; then the topic files from the routing table (motion for anything that travels, shapes for shields/pillars/volumes, scale for giants, sequence for combos, stylized only when the brief's `style` asks for it, realism for photographic fire/smoke, cases for a specific visual failure). Read `vfx examples show <name>` for the matching example's layer plan. For an existing effect run `vfx effect-context <ID>` and read its history so you do not repeat a failed change.
2. **Brief.** Write `vfx/briefs/<ID>.json` (three key frames, palette roles, beats, layer plan, acceptance, avoid). Format in `design.md`.
3. **Textures.** Math shapes (glows, rings, noise, trails, distortion maps) and a starter set of painted smoke/explosion/wisp/crack/ice textures exist after `init`. Complex painted shapes (flame, slash, smoke, crack, ice, rune) come from an image generation model — follow `textures.md`. Measure every texture with `vfx texture-info` before using its angle. Do not draw complex painted shapes with Python; if no image tool is available, write the prompt into `vfx/texture_prompts.json` and ask the user for the image.
4. **Recipe.** Write `vfx/src/<ID>.py` defining `recipe()` with the primitives below. Follow the verified engine rules in `engine-conventions.md` instead of guessing axes, units or blend behaviour.
5. `vfx brief-validate <ID>` and `vfx lint --ids <ID>`. Lint errors must be fixed; warnings are craft hints the render decides.
6. `vfx build --ids <ID>`, then `vfx review --ids <ID> --note "<what this round changed>"`.
7. **Look at the images.** Open every path the review returns (`sheets`, `compare`, `details.*.sheet`). Flags only point at likely problems; never judge from flags alone.
8. Fix **one class of problem per round**, 3–5 rounds per effect.
9. **Independent review.** The author never scores its own effect. Run `vfx review-handoff <ID>` and give that brief, unchanged, to a separate agent that has not seen the recipe (see the `vfx-review` skill). When the report exists, run `vfx review-submit <evidence_id> <report_file> --reviewer <that agent's id>` — never `author` or `self`, and never write the report yourself.
10. `vfx overview`, then `vfx effect-verify <ID>`. Only `verified: true` may be reported as done.

## Three ways to make an effect (pick per effect)

| Way | How | Plays in |
|---|---|---|
| **Procedural** | layered primitives in a Python recipe, painted textures, EffekseerCore build, Godot review | Effekseer → Godot |
| **Video flipbook** | an image-to-video model paints the motion on black; `vfx video-flipbook` keys, crops, masks and packs it, `vfx video-grade` gives every sheet of an element the same cel-shaded look | Unity (URP), or Effekseer → Godot |
| **Combined** | the sheet is the body layer of a recipe (`video_body(...)`); primitives add the contact flash, sparks, rings, cracks, decals and heat haze | Effekseer → Godot, Unity |

A video clip is a body, never a finished effect: generate it with a first and a last frame on pure black, skip opening white flashes, grade every sheet of one element with the same ramp, and no hit-stop while it plays (hit-stop freezes the flipbook). Pipeline: `vfx video-first-frame` → generate clip → `vfx video-timeline` → `vfx video-flipbook --grid 8 8` → `vfx video-grade` → `vfx texture-audit`. Every clip's prompt and parameters are recorded in `vfx/video_prompts.json`.

## Craft rules (every recipe is built on these)

1. **Time structure**: anticipation (2–14 frames) → contact flash (2–5 frames) → body (8–20) → secondary (10–40) → dissipation (20–60, most of the duration). Heals/shields/buffs drop the contact frame for a slow fade-in; charges invert it (long inward build, one release).
2. **Value layering**: a white-hot core, a saturated body and a darker rim or residue — never one flat colour.
3. **Shape change**: the body erodes (alpha cutoff dissolve), wobbles (UV distortion) or sweeps open; scale and opacity alone read as a sticker.
4. **Varied speed**: particles burst out fast, then hang and droop (eased travel), never constant speed in a line.
5. **Screen feedback**: bloom, environment flash and camera kick on impact (manifest `impact`, `light`, `peak`); the effect must still work with them off (`--profile bare`).
6. **Elements differ in at least three of shape, motion, rhythm, material, secondary** — never a recolour. Fire rises with embers and dark smoke; ice overshoots, holds, then shatters; dark draws inward; poison drifts slow with bubbles; lightning strikes, return stroke, after-flicker.
7. **Projectiles**: no contact frame; the impact is a separate effect triggered by `Vfx.launch`'s `arrived` signal. Head layers follow the handle; trail layers use `inherit=TRAIL` so the path draws itself. The impact's `delivery` points back to the projectile ID.
8. **Budgets**: hit ≤ 60 particle instances, projectile ≤ 100, element skill ≤ 150, boss ≤ 250. At most three screen-sized additive layers alive at once. Textures 128–256 px; painted main shapes 512 px; 4×4 flipbook sheets 1024 px.

## Layer primitives (~30, from `vfxkit.primitives`)

Layers draw in list order — later layers on top. Units: `life`/`delay`/`interval` in 60 FPS frames; velocity per frame; angles in degrees; colours RGBA 0–255; curves as `[[percent_of_life, value], ...]`. Manifest `duration`/`peak` in seconds.

| Primitive | Use |
|---|---|
| `flash` / `glow` | contact star, soft bloom under a shape |
| `shadow` | dark backing behind an additive core |
| `radial_sparks` / `spark_burst` | sparks, needles, rising streaks; hit/explosion sparks in three tiers (long fast streaks, main body, ~20% heavy bouncing sparks) |
| `motes` | embers, frost dust, magic motes, inward gathering |
| `shock_ring` / `tilted_ring` | shock wave, rising halo, shrinking ring; ring in a 3D plane |
| `slash_arc` | blade arc — crescent ring with eased sweep + dissolve |
| `wisps` | broken energy strokes, vortex strands, ground licks |
| `orbit_band` | accretion disk, orbiting rune ring |
| `smoke` / `billow` | smoke, fog, dust; fireball from the painted 4×4 explosion flipbook + colour ramp |
| `flame` | flame tongues, fire walls, ground fire (flipbook growing from its base, cooling white → colour → dark) |
| `video_body(name, texture, grid, ...)` | body whose shape keeps changing (geyser, fire-to-smoke, looping orb) |
| `decal` | seals, cracks, scorch marks (ground-plane, depth tested) |
| `standing` | spikes, bolts, beams (YAxisFixed sprite pivoting at its base) |
| `column` | light pillar, aura (procedural cylinder + scrolling streaks + fresnel) |
| `mesh` / `crystal` | spheres, cones, cylinders; ice spikes/shards (six-sided tapering cylinder + cellular texture + fresnel) |
| `shell` / `shell_fragments` | shock bubble / implosion; real geometric break-up (six partial sphere sheets that separate and tumble) |
| `heat_haze` / `distortion_ring` | heat shimmer, refractive shock wave (`BackDistortion`) |
| `slice_line` | long thin line at release (aspect ratio above 40:1, 8–15 frames) |
| `spray(end)` / `debris` | directional spray along the shot; dark tumbling chunks with gravity, can land |
| `decay(layer, color)` | glow → grey smoke afterimage (additive copy starts a few frames later, lives 1.6–2.2× as long) |
| `beam(name, core, body, rim, ...)` | sustained beam the game aims and sweeps every frame (`Vfx.beam()` → `aim()` → `release()`); `bind` equations stretch it to `@In0` |
| `charge_chain(name, anchors, ...)` | arcs lighting a chain of points one after another (dorsal plates, coils, ley line) |
| Stylized (only when the brief asks): `hard_edge`, `stylized_pair`, `spiral_ribbons`, `spike_crown`, `speed_streaks`, `sparkle` | hard-edged toon shapes |

Helpers: `ramp(...)` colour over life (3–5 stops), `fade(color, alpha)`, `POP`/`DISSOLVE` curves, `sustain(layer, interval)` (projectile emitter), `held(layer, interval)` (steady beam, no loop seam), `slash_set(colors, roll, ...)` (one blade at three widths: dim afterimage, saturated body, white-hot edge), `swing(layers, yaw)` (arc through 3D space), `beam_inputs(length, power)`, `TRAIL` inheritance, `lifetime()`/`budget()`.

Layer fields beyond PVA/scale/colour: `collide` (floor bounce), `soft` (fade where the particle meets opaque geometry — Forward+ only), `bind` (position/scale recomputed every frame from game inputs `@In0..@In3`), `size`/`size_end`/`size_curve`, `color_end`/`color_curve`, `travel`, `spawn`, `forces` (gravity, turbulence, vortex), `alpha_texture` + `cutoff` + `edge` (dissolve with hot rim), `distortion_texture`, `blend_texture`, `falloff` (fresnel), `flipbook`, `pivot`, `ring{...}`, `inherit`, `track_size`, `material`, `children`. Use only fields `vfx layer-schema` knows; extend the compiler instead of writing raw property paths.

## Recipe skeleton

```python
# vfx/src/VFX_Hit_Spark.py
from vfxkit.primitives import *

def recipe():
    hot = (255, 240, 200, 255)
    return effect('Hit_Spark', 'Spark Hit', 'hit', 'physical', .4, [
        flash('Contact flash', WHITE, 2.2, life=4, delay=1),
        glow('Bloom', (255, 170, 70, 170), 1.6, life=9, delay=1),
        radial_sparks('Sparks', 10, hot, color_end=(255, 120, 30, 255), distance=(.8, 1.7), life=(12, 16), delay=1, gravity=.0018),
        smoke('Dust', (185, 160, 135, 200), count=2, size=(.5, .7), life=(13, 14), delay=4),
    ], peak=.03, impact=.3, delivery=MELEE, design='One-line description of what the player sees.')
```

`effect('Hit_Spark', ...)` produces the ID `VFX_Hit_Spark`, which must match the file name. Files starting with `_` are shared helpers. `effect()` fields: `category` (hit/slash/projectile/element/status/boss…), `element`, `duration`, `peak` (contact moment), `attach` (ground/body/impact/caster/caster_ground/projectile), `delivery` (SELF/MELEE/TARGETED/area/projectile/BEAM), `flight`/`arc` (projectile), `hold` (beam), `scale` (`'giant'`, `'kaiju'`, a number, or `{world, time, budget}` — build at character scale, declare scale instead of hand-scaling), `screen` (shake/flash_frames/hitstop), `stage` (blockout/detail/polish), `design` (one sentence of what the player sees).

Scale: `scale='kaiju'` builds a character-scale recipe 40× larger and 2.5× slower (sizes, speeds, gravity, budgets and the review camera all follow).

## Using the effects in a game (Godot)

```gdscript
var handle = Vfx.play("VFX_Fire_Explosion", position)
var shot = Vfx.launch("VFX_Projectile_Fire", from, to)
shot.arrived.connect(func(at): Vfx.play("VFX_Fire_Explosion", at))
var ray = Vfx.beam("VFX_Kaiju_Atomic_Beam", mouth, target)
ray.aim(mouth, new_target)   # each frame: sweep, follow the head
ray.release()                # narrows and fades out, then frees itself
```

Screen feedback is manifest data (`screen=`), played by the Lab and handed to the game via `Vfx.screen_cue` — never a separate hand-tuned guess. Effects end up as `.efk` runtime exports and `.efkefc` sources with a `vfx_manifest.json`.

## The 16 shipped examples

Four ranged pairs (projectile + impact), five singles, one kaiju set — complete recipes with briefs, painted textures and the prompts that made them (`vfx/examples/` in the repo; `vfx examples show <name>` prints the layer plan).

| Group | Effects | Teaches |
|---|---|---|
| `fire` | `VFX_Projectile_Fire` → `VFX_Fire_Explosion` | flipbook billows, colour ramps, `decay()`, directional spray/debris |
| `ice` | `VFX_Projectile_Ice` → `VFX_Ice_Spikes` | crystal meshes, fresnel edges, hold-then-shatter rhythm |
| `poison` | `VFX_Projectile_Poison` → `VFX_Poison_Cloud` | lobbed arc flight, glossy deformed-mesh glob, floor collision |
| `dark` | `VFX_Projectile_Dark` → `VFX_Dark_Vortex` | alpha-black body, inward motion, tilted two-half accretion disk, black impact frame |
| `hit` | `VFX_Hit_Heavy` | 2-frame anticipation, 5-frame contact, three spark tiers, refraction wave |
| `slash` | `VFX_Slash_Fire` | `slash_set()` + `swing()` in a yawed 3D plane, flame tongues |
| `charge` | `VFX_Magic_Charge` | 1-second inward build, orbit rings, imploding shells, one release |
| `shield` | `VFX_Shield_Dome` | fresnel shell, overshoot pop, hold with scan bands, `shell_fragments` break |
| `heal` | `VFX_Heal` | no impact frame, floor seal, rising rings/motes, gentle bloom |
| `kaiju` | `VFX_Kaiju_Atomic_Charge`, `VFX_Kaiju_Atomic_Beam`, `VFX_Kaiju_Explosion` | `scale='kaiju'`, `charge_chain()` up the dorsal plates, sweepable `beam()`, photographic explosion with soot |

Historical independent review: 11 of 16 judged `ship`; `VFX_Projectile_Ice` (flat lance, no white core, no shape change in flight) and `VFX_Projectile_Dark` (nothing stays on the path after arrival) were judged `iterate`. Scores are a reference, not verification of your build — rebuild, review and score again. Three diagnosed before/after cases in `references/cases.md`: fire explosion (contact held white too long), projectile (trail smoke dies with the head), shield (parameters written but the shape does not change).

## Review loop and flags

`vfx review` renders the effect in the Godot Lab (two dummies, combat staging) and returns the whole-timeline strip (`vfx/previews/strips/<ID>.png`, ≤18 tiles, frame numbers at 60 FPS from the effect's start), a compare image vs the previous round, a key-frame sheet, `flags`, `metrics`, `history` and an `evidence` ID. Read the strip with these questions: can you tell what it is from the first lit tile? Is the contact the brightest moment, only a few frames? Does the main shape erode/sweep or only scale and fade? Do secondaries burst fast then slow, in the element's direction? Do arcs/pillars/decals sit on or under the dummy? On a bright background (`--bright`), do alpha layers still work?

| Flag | Meaning | First fix |
|---|---|---|
| `barely visible` | < 0.25% of stage changes at strongest frame | body too small or too dark |
| `dead tail` | last 35% has no frame above 5% of peak energy | shorten duration/trailing lives, or make dissipation visible |
| `blown out` | > 10% pure white for > 2 sampled frames | smaller glow, less emissive |
| `cut off` | still clearly visible on the last frame | duration too short |
| `off-peak contact` | whitest frame > 6 frames from manifest `peak` | move the contact or `peak` |
| `lingering flash` | near-peak white lasts > 12 frames around contact | contact should be 2–5 frames |
| `no white-hot core` / `washed out` | almost no pixel above 85% brightness / no saturated body at peak | add a hot core / restore saturation |
| `sinks` (fire only) | mass moves down after contact | fire should rise |
| `expands while charging` (dark only) | radius grows before release | dark should draw inward |

Variants: `--view close` (inspection camera only), `--profile bare` (no Lab bloom/flash/kick), `--bright` (bright background). Each stored separately; the baseline for verification is standard/default.

Sequences (combos): measure event times in the game, write `vfx/sequences/<SEQ_ID>.json`, go **blockout → detail → polish**. The blockout uses basic shapes and solid colours only and must get an independent `ship` before any texture work. Detail adds references with steal lists; polish adds a paintover concept (`vfx paintover`) and the finisher's screen feedback. Cut any element that does not carry the theme and record it in `cut`.

## Hard rules

- Every effect has the time structure and value layering above; the body changes shape, never only scales and fades.
- Elements differ in at least three of shape, motion, rhythm, material, secondary — never a recolour.
- Do not draw complex painted shapes with Python.
- Keep generated originals in `vfx/textures/generated/`, processed copies in `vfx/textures/processed/`; record every prompt.
- A full `vfx build` (no `--ids`) prunes outputs of effects this skill built whose source left `vfx/src/`; use `--ids` for partial work.
- Never claim export, playback, device performance or recording success without actually running and checking it.
- `soft` particles are verified in Forward+ only (the Compatibility renderer has no depth texture).
- Review metrics are pixel heuristics on the real viewport, not GPU or overdraw measurements. Headless Linux capture is not supported.

## Output checklist

- Brief written (three key frames, palette roles, beats, layer plan, acceptance, avoid) and `brief-validate` passed.
- Recipe uses only known layer fields (`vfx layer-schema`); lint clean (errors fixed).
- Built via EffekseerCore with save/open read-back; filmstrip reviewed in the real Godot Lab — images actually opened and judged, not flags alone.
- 3–5 rounds max, one problem class per round, history read before each new round.
- Independent review submitted via `vfx review-submit` (separate agent, never the author); `vfx effect-verify` reports `verified: true`.
- Library kept together under version control (`vfx/src`, `vfx/briefs`, textures, `.efkefc`, `.efk`, manifest, overview pages, `metrics.json`).

## Deliver & verify

```bash
sh <skill>/scripts/vfx doctor
sh <skill>/scripts/vfx init
sh <skill>/scripts/vfx examples add fire
sh <skill>/scripts/vfx build --ids VFX_Projectile_Fire VFX_Fire_Explosion
sh <skill>/scripts/vfx review --ids VFX_Projectile_Fire VFX_Fire_Explosion --note "baseline"
# Open the strip + key-frame sheet the review returns; judge the 5 strip questions above.
sh <skill>/scripts/vfx review-handoff <ID>   # independent review (vfx-review skill)
sh <skill>/scripts/vfx overview
sh <skill>/scripts/vfx effect-verify <ID>    # only verified: true is done
```

## Reference files

- `~/workspace/effekseer-vfx-skill/skills/effekseer-vfx/SKILL.md` — upstream skill (full text).
- `~/workspace/effekseer-vfx-skill/skills/effekseer-vfx/references/` — craft, design, layering, timing, skeletons, primitives, engine-conventions, examples, review, video-flipbook, godot, scale, sequence, stylized, realism, cases, textures, motion, shapes, reference, cli.
- `~/workspace/effekseer-vfx-skill/skills/effekseer-vfx/assets/examples/` — the 16 example recipes, briefs, textures, `catalog.json`.
- `~/workspace/effekseer-vfx-skill/skills/effekseer-vfx/assets/godot-lab/` — the Godot Lab project (`Vfx.gd` API).
- `~/workspace/effekseer-vfx-skill/skills/effekseer-vfx/assets/unity/` — Unity URP flipbook package (`com.vfx-skill.flipbook`).
