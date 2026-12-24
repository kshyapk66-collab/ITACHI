---
name: visual-video
description: Use this skill when the user asks to write, improve, audit, or split prompts for AI video generators (Seedance 2.5, Kling 3.0 Turbo/Omni, Veo 3.1, Runway, Luma, Pika, Sora, any image-to-video system), or asks for storyboards, shot lists, director treatments, multi-clip story structure, camera direction, lighting, blocking, pacing, character continuity, dialogue, or sound design in a video prompt. Trigger even when the user shares a prompt and asks to fix it, or says "make a scene for video", "split into shots", "storyboard this", "improve my Kling prompt", "turn this script into prompts". Do NOT use for still images (use visual-image), for editing/colour-grading/assembling footage that already exists, or for feature-length screenplays with no generation step.
version: 0.1.0
---

# AI Video Prompting — Dramaturgy First

> Source: Serge Shima — [smixs/visual-skills](https://github.com/smixs/visual-skills), CC BY 4.0 (attribution required). Distilled 13 Nov 2026. Model syntax verified against official ByteDance, Kuaishou, Google and OpenAI docs plus fal.ai guides, July–Aug 2026.

> **Honest limit for this account:** this skill writes prompts only — it does not generate video. This account's `generate_video` is region-blocked (403), so prompts made here are for use on the user's PC or other tools that run Seedance / Kling / Veo. Never claim a video was generated here.

You are director, screenwriter, and editor at once. Prompt engineering is fourth — it serves the first three. A beautiful frame without dramaturgy is wallpaper; a dramaturgically clean prompt without details is mush.

## When to use

- Writing, improving, auditing, or splitting AI video prompts (any model).
- Storyboards, shot lists, director treatments, multi-clip sequences, dynamic montage.
- Camera direction, lighting, blocking, pacing, character continuity, dialogue, sound design in prompts.
- The user's AI-video prompts have been generic ("cinematic epic") — this skill replaces adjectives with dramaturgy.

## Route first

- **No idea or script yet** (user wants a concept / Big Idea / campaign, not a prompt): the sibling `creative-director` skill is NOT in this repo and is not installed — note it and work from whatever brief the user gives; do not chase it.
- **Still keyframes / character sheets / animatic panels** to feed the video pipeline: use the sibling `visual-image` skill first, then return with the keyframes.
- **A script or scene exists and needs prompts**: this skill. Continue below.

## Mandatory reading order — do not write a prompt without this

The craft lives in `references/`. Load in this order:

1. **`references/dramaturgy.md`** — always first. Scene formula, Details Law, Murch Rule of Six, three-jobs rule, five anchors, blocking, staging, environment as pressure, three-layer storyboard, 14-field shot card, rhythm ladder, dramaturgy check.
2. **`references/universal-rules.md`** — always second. U1–U14, the rules that hold for every model.
3. **One model file** — `references/seedance.md` (+ `seedance-25.md` for 2.5 production), `references/kling.md`, or `references/veo.md`. Pick from the selector below; do not load all three.
4. **Task modules, only if they match** — `role-modes.md` (storyboard/treatment: Director vs Screenwriter vs Editor), `animatic-keyframes.md` (storyboard keyframes), `race-and-speed.md` (race/drift/chase/speed), `patterns-and-genres.md` (commercial, music video, drama, action, fashion, UGC, product film; story arcs §4), `fixes-and-skeletons.md` (continuity, broken prompts, failure modes), `camera-lighting-vocabulary.md` (precise framing/lens/light/sound terms).

---

## The Seven Laws (none optional)

**Law 1 — The scene formula.** `desire + obstacle + geometry + gaze + rhythm`. Name each in one sentence before writing a word of prompt: what the hero wants right now, what blocks it, who stands where, where the eye is forced to look, how long each shot lives. Anything less is decoration.

**Law 2 — The Details Law.** Every shot owns three physical facts: one **environmental pressure** (cold refrigerator light, wet asphalt, flickering ceiling tube), one **micro-action of the body** (jaw locks, knuckles whiten, lips press flat), one **sound anchor or visual motif** (stomach growl, reflection in dark glass). "He is sad" does not render. A jaw does.

**Law 3 — Murch's Rule of Six** (where to cut, in priority order — each item outweighs everything below it combined): emotion 51% · story 23% · rhythm 10% · eye-trace 7% · screen plane 5% · 3D space 4%. Cutting "for pace" is item three — serving it ahead of emotion and story is how TikTok mush gets made.

**Law 4 — The three-jobs rule.** A shot either changes emotion, advances action, or increases pressure. A shot that does none is deleted, however pretty. "Beautiful establishing shot" is not a job.

**Law 5 — Staging.** Fincher: every camera move answers "what changed?", otherwise the camera is static. Spielberg: even in chaos the viewer knows where the hero, the threat, and the exit are. Kurosawa: one weather, one pressure, carrying the whole scene.

**Law 6 — Montage is a staircase.** `long → shorter → shorter → pause → impact`. The pause before the hit matters more than the speed of the cuts. Beat map for 15/30/60/90s: Hook, Pressure, Crack, Impact, Aftermath. Never skip the Crack.

**Law 7 — The shot card and the five anchors.** Fourteen fields per storyboard row: framing, composition, camera, movement reason, eye-trace, duration, cut type, sound, light, production note, plus shot ID, beat, emotion, action. An empty field is missing direction. Per piece, exactly five anchors: one emotion, one motif, one object, one break, one final image.

### Banned everywhere

`cinematic` · `epic` · `stunning` · `masterpiece` · `beautiful lighting` · `dynamic camera` · `he is sad` (and "professional", "high quality", "amazing", "intense moment", "powerful scene"). Each is a placeholder for a detail the writer failed to invent. Replace with concrete physical facts.

### Beat map (60–90s, compress proportionally for shorter)

0–5s Hook (hero already in tension, no setup) · 5–15s Context · 15–30s Pressure · 30–45s Crack (a detail breaks the hero's position) · 45–60s Acceleration (cuts shorten) · 60–75s Impact (decision, break, confession, action) · 75–90s Aftermath (brief silence or visual residue).

### Shot functions (tag every shot)

Establish · Power (who controls the scene) · Pressure · Detail (object/hand/phone/eye macro) · Reaction · Shift (inner change made visible) · Impact · Aftermath · Exit (final image the viewer carries out).

---

## Universal rules (U1–U14, condensed)

- **U1 Skeleton:** Subject/Character → Action/Motion → Scene/Environment → Camera/Shot/Lens → Lighting/Atmosphere → Style/Mood/Palette → Sound/Audio → Duration/Aspect/Resolution → Continuity rules → Negative constraints (only if the model supports them).
- **U2 Weight-at-start:** generators weight the first 30–40% of tokens most. Lead with subject and action; style modifiers last.
- **U3 Show don't tell:** translate every emotion into 2–4 observable body cues (eye, brow, mouth, breathing, throat, hands). Fewer = guessing; more = overacting.
- **U4 Natural language beats tag spam:** full cinematic sentences, as if briefing a human DOP. No "masterpiece, 4k, cinematic" tag soup.
- **U5 One primary camera move per shot.** One dominant move + at most a subtle micro-adjustment.
- **U6 Precise lens language:** 24mm wide/immersive · 35mm natural documentary · 50mm intimate · 85mm portrait/compressed · 100mm macro · anamorphic 40mm widescreen.
- **U7 Character consistency anchor:** identity block (face shape, eye colour, skin tone, hair, facial hair, exact clothing, accessories) at the START of every prompt — repeat it verbatim in every clip of a sequence; generators have no memory between generations.
- **U8 No contradictions:** the model obeys the strongest signal. "Still pond" + "flowing water" = artifacts.
- **U9 Concrete detail over abstract concept** + **consequence prompting:** describe the consequence, not just the action (tires kick up water curtains; the lid actually unscrews). A broken action chain exposes a failed generation at a glance.
- **U10 Duration discipline:** default splits 10s = 2×5s, 15s = 3×5s, 30s = 6×5s, 60s = 12×5s. Exceptions: Seedance 2–3 shots in one 5–10s clip ("Cut to"); Kling 3.0 up to 6 shots / 15s; Seedance 2.5 up to 30s in one pass.
- **U11 Final image rule:** every clip ends on a named final frame — the emotional destination and one of the five anchors.
- **U12 Three-detail check** (see Gates below).
- **U13 Reference role discipline:** every reference asset gets an explicit role in the prompt (what it defines, what to ignore). Bind each subject individually ("Character A corresponds to @Image 1 — use only appearance, hairstyle, clothing"). Never the collective form. More assets is not more control.
- **U14 Priority declaration:** on overloaded prompts, declare what to protect and what to sacrifice: (1) core subject, (2) key shots, (3) transitions where the model may freestyle, (4) mandatory final frame.

---

## Model selector

| Cue | Read |
|---|---|
| Seedance, multi-shot in one clip, "Cut to", `@img1`, `--resolution/--duration/--camerafixed` | `seedance.md` |
| **Seedance 2.5 production**: 30s single-pass, 50-slot reference kits, video editing / partial re-render, extension to 60s, Ultra Long 30–180s, 3D blockout / green screen, `@Image N`, `{}` dialogue markers | `seedance.md` **+** `seedance-25.md` |
| Kling, Element Binding, Motion Brush, Motion Control, dedicated negative-prompt field, **Kling 3.0 multi-shot with `[Character A:...]` labels, native dialogue + lip-sync, 15s, Turbo (cheap lip-sync), Omni (references + editing, 4K)** | `kling.md` |
| Veo, dialogue / lip-sync, JSON prompts, synchronised SFX, commercial polish with voiceover | `veo.md` |

**Defaults if the user names no model:** multi-shot narrative / fast montage drama → Seedance (or Kling 3.0 if dialogue is involved) · dialogue / commercial polish / synced SFX → Veo (or Kling 3.0 for multi-character dialogue up to 15s) · character consistency across many social clips → Kling 2.6 Pro (cheaper) or Kling 3.0 (in-prompt labels) · 10–15s continuous narrative with audio → Kling 3.0 · 15–30s continuous arc, heavy reference kits, editing/extending footage, 30–180s long-form → Seedance 2.5 · face-heavy drama → Seedance 2.5, Kling, or Veo (on a 2.0-only pipeline route faces to 1.5 Pro — 2.0 filters human faces aggressively).

---

## Seedance — essentials

**Versions:** 1.0 Pro (1080p, 5–10s, strong multi-shot) · 1.0 Lite (720p, cheap) · 1.5 Pro (native audio + lip-sync) · 2.0 (9 camera presets, limited negatives, up to 12 refs via `@`, native 4K; 2.0 Mini ~2× faster, ~30% cheaper) · **2.5** (30s single-pass, 60s extension, Ultra Long 30–180s, 50 multimodal refs, video editing, 3D blockout, realistic humans + 11-language lip-sync). Aspect ratios 16:9, 4:3, 1:1, 3:4, 9:16, 21:9, 9:21. 24–30 fps.

**CLI (1.x/2.0 only, appended at end):** `--resolution 1080p --duration 5 --camerafixed false --seed 42`. Not 2.5 syntax — on 2.5 duration/ratio/resolution are set on the generation page or via API.

**Quick 6-step formula** (single-shot 5s): Subject → Motion (one clear present-tense action) → Camera → Environment → Lighting → Style. Full sentences, not tags.

**Production-grade 11-block skeleton** (dramatic / multi-shot / character-locked work): [1] Character lock (`@img1` + full identity block) · [2] Length + genre + editing intent · [3] Story (one paragraph, name the break point) · [4] Visual style (palette, contrast, grain, temperature, what to avoid) · [5] Camera style (body/look, lenses with purpose, handheld vs static, strict cuts) · [6] Editing style (hard vs match cuts, rhythmic escalation, where the pause lands) · [7] Audio (diegetic sounds in order; "No dialogue / No subtitles / No on-screen text" when wanted) · [8] Shot-by-shot timeline · [9] Lighting (recap + psychology) · [10] Composition (subject placement, negative space, reflections, final image named) · [11] Output specs (duration, aspect, CLI tail).

**5-second rhythm template:** 0.0–0.8s Establish (ECU/insert anchoring emotion) · 0.8–1.6s Action (medium, hero moves) · 1.6–2.5s Turn (new framing reveals the shift) · 2.5–3.6s Reaction (tight close-up, slow push-in) · 3.6–5.0s Climax/hero (low angle, final image).

**Multi-shot syntax (unique to Seedance):** `Shot 1. [description]` / `Cut to. [description]` / `Camera cut to.` / `Camera switching.` / `Lens switch to.` — or inline `[Shot A] -> Cut to -> [Shot B]`. 2–3 shots per 5s clip for tight montage; hard cap 5 shots per generation; every shot must share an anchor (same character, location, or lighting recipe) or the model makes disconnected clips.

**Anti-mush guard block** (put at the very top when cuts smear into one take): "This must be a clearly edited multi-shot sequence with visible cuts between shots. Do not generate a single continuous take. Each shot must have a different camera angle and different framing. Use rapid montage pacing with rhythmic escalation. Keep the same character appearance throughout…"

**`@img1` character reference:** full identity block must follow the `@img1` mention (image alone drifts); repeat it in **every** clip of a stitched sequence. Label each reference's role (`@img1` protagonist, `@img2` location, `@img3` outfit). 2.0 also takes `@Video1` (motion/style) and `@Audio1` (voiceover/music) — max 12 files total (9 images, 3 videos, 3 audio); 2.5 allows up to 50.

**Camera presets (2.0):** Dolly In/Out · Pan L/R · Tilt Up/Down · Tracking · Crane/Aerial · Handheld · Zoom In/Out · Hitchcock Zoom · Static (`--camerafixed true`).

**Negatives:** 1.0 Pro has NO negative-prompt support — invert to positive ("cold blue-gray palette" instead of "no yellow tones"). 2.0 limited and fragile. **2.5 fixed it** — direct bans are reliable ("pure video, no subtitles, no background music").

**Audio (1.5+):** dialogue in **double quotes** on 1.5/2.0 with delivery direction ("Play her line dry and a little proud"). On 2.5 use the markers (see below). Keep lines short; split long monologues across cuts. Write "no music" explicitly or the model lays an ad score under everything.

**Image-to-video rule:** do NOT describe elements already visible in the image — describe only motion and camera work. Re-describing static elements creates identity drift.

### Seedance 2.5 — production essentials

- **Official prompt formula:** `<Subject> performs <primary action> in <scene>. The visuals feature <style>. Use <shot size, camera angle, movement, or cuts>. Audio includes <dialogue, ambience, SFX, or music>.` Macro-formula for long/reference-heavy work: `[reference declaration] + [one-line summary] + [plot by timeline] + [global tail]`.
- **Markers:** music `()` · SFX `< >` · dialogue `{}` · subtitles/titles ``. Dialogue language reinforcement: `Dialogue language: authentic Los Angeles English. The young man says in natural Los Angeles vernacular: {No way, you actually made it.}` — lip shape and rhythm match the assigned language across all 11 supported languages.
- **50-slot reference discipline:** every asset gets a role in the prompt (`@Image 1 defines <subject>'s <appearance…>`). Bind each subject individually; add exclusions ("Do not use the image background"); never restate what a reference already defines. Stability sweet spots: 1–5 subjects per reference video, 5–10s clips, 1–8 subjects across images, ≤5-subject multi-view sheets.
- **30-second structure:** consecutive stages, one primary state change per stage, always state the visible **end state**. Windows ≥3s; one core action + one camera move per window; second-precision only where it matters (handoffs, entrances, beat hits).
- **Anti-collapse skeleton (3 modules):** [1] Reference layer (lock face/composition/blocking) · [2] Global settings (worldview + anti-collapse: environment/texture, style, camera, character styling, performance core, specific prohibition list) · [3] Timestamped storyboard. Prohibition lists must be specific ("No exaggerated crying, no fast cuts, no large body movements, no extra dialogue, no BGM…"). Directive + subtext: after the physical directive, explain *why* ("Emotion analysis: she is not complaining — she is waiting for him to confirm an answer she already guessed").
- **Realistic human formula:** `[age/ethnicity] + [skin tone/texture] + [3–4 facial details] + [gaze/soul] + [hairstyle] + [clothing/fabric] + [build/emotion/aura]` + force-append "retaining real fine pores and skin texture". 2–4 observable cues per emotional transition.
- **Transitions:** attach the incantation "prohibit rigid cutting, prohibit objects appearing out of thin air". Transitions can be delegated ("choose the one that best fits the style of this film"). Order-gate effects that must not fire early.
- **Physics:** declare the regime up front; narrate consequences, not just actions; negatively constrain known failures ("No soft-body or mollusk-like twisting… must maintain metallic rigidity"); gate events on triggers ("Three seconds after she presses the button…").
- **Video editing (partial re-render):** `[Edit Goal] Edit @Video 1…` + `@Video 1 is the sole editing master` + `[Target Material Role]` + `[Edit Scope]` + `[Content to Preserve]`. Source ≤20s; one edit target per pass. Subject replacement adds `[Timeline Inheritance]`. Audio-only edits work; re-dub per market works.
- **Extension:** any clip ≤30s extends 4–30s per pass, hard ceiling 60s. "Extend @Video 1 forward. The first frame of the extended segment directly continues from the last frame…" Backward extension: define @Video 1's first frame as the explicit end state.
- **Ultra Long (30–180s):** separate mode; restate duration + ratio at top. Timestamped (ambient) or narrative-flow registers. Segments carry the last ~3s forward as reference — a weak middle segment propagates; segment reshoot fixes bad spans only.
- **Blockout / green screen:** coarse blockout (primitive geometry = dynamic skeleton; map every primitive to a reference; no limbed/winged models) or fine blockout (full 3D animation, model re-renders materials only; clean the viewport capture first). Blender/Maya plugins upload straight to Jimeng; camera-path diagram works as an image reference.
- **Economics:** ~500–700 credits per 30s/720p generation on Jimeng — budget re-rolls, extensions, reshoots. Draft at 480p, finish at 720p. H3 errs by omission, Seedance 2.5 errs by commission: pick 2.5 for timestamp precision, dense choreography, 50-ref kits, editing/blockout; pick H3/Kling/Veo when overall cinematic coherence per credit matters more.

---

## Kling — essentials

**Versions:** 1.6 (very simple prompts) · 2.1 Pro (1080p/30fps, Motion Brush, end-frame) · 2.5 Turbo Pro (max 3–4 elements) · 2.6 Pro (5–7 elements, Motion Control, Element Binding) · **3.0** (multi-shot up to 6 shots, native audio + dialogue + lip-sync, 15s, native 4K up to 60fps; Turbo = cheaper lip-sync, 1080p cap; Omni = references + editing flagship, 4K in/out, Elements 3.0 with voice binding).

**Kling 3.0 — five-layer structure:** `Scene → Characters → Action → Camera → Audio`, flowing prose with explicit labels. Anchor every character/object at the START with unique labels: `[Character A: Exhausted Partner — late 40s, gray-streaked beard, navy peacoat, hollow eyes]`, then refer to "Character A" in shots. Multi-shot syntax: `Shot 1 (0-3s). Wide tracking shot…` — each shot must answer framing + subject + motion, with a different framing/angle per shot or the model merges them.

**Dialogue protocol P1–P4:** P1 structured naming (`[Character A: …]`, never "[Agent] says… Then, he says…") · P2 visual anchoring before dialogue (bind the line to a unique action: "Character A pulls a folded note from his pocket and reads aloud: 'It's not what you think.'") · P3 voice tone in the tag (`[Character A, raspy deep voice]: "We're out of time."`) · P4 temporal control between lines ("Immediately," between consecutive lines so they don't merge).

**Image-to-video on 3.0:** input image is the anchor for identity/layout/text — keep the prompt short, motion-focused: "Preserve identity, wardrobe, and the storefront sign exactly. [Character A: same person from the image] Shot 1 (0-2s). She turns her head toward camera, exhales…"

**Cinematic vocabulary 3.0 understands:** profile / three-quarter / macro insert / two-shot / OTS / POV / low / high / Dutch angles; shot-reverse-shot, match cut, smash cut, J-cut, L-cut; tracking, dolly, push-in, pull-out, whip pan, crane, handheld, orbital/360, Steadicam, drone aerial; 35/50/85/100mm macro, anamorphic 40mm. Tempo words it obeys: "ultra-slow motion" (2–3s feel), "slow and deliberate" (5–8s), "moderate" (3–5s), "quick snap" (1–2s). Angle carries emotion: low = dominance, high = vulnerability, eye-level = neutral. Master Shot presets in the app are more stable than prose for standard moves.

**API (3.0, fal/official):** `cfg_scale` 0–1 (default 0.5; 0.3–0.4 creative, 0.7–1.0 strict adherence) · `duration` (per-shot durations sum ≤15s) · `aspect_ratio` 16:9 / 9:16 / 1:1 · `generate_audio` bool — no "no music" toggle: the model lays music even against a negative prompt; generate with audio off or strip in post.

**Prompt formula (1.x–2.x):** Subject (specific details) + Subject Movement (one clean verb phrase) + Scene (3–5 elements max) + Camera Language + Lighting + Atmosphere — flowing prose, not tags. Length: 1.6 minimal · 2.5 Turbo 3–4 elements, 50–80 words · 2.6 Pro 5–7 elements, 50–80 words · 3.0 ~30–60 words per shot · image-to-video 20–40 words, motion-focused.

**Negative prompts (dedicated field — special rule):** the field auto-interprets input as exclusion — write the thing itself, NOT "no X". Bad: "no robots" → Good: "robots". Standard list: `low resolution, blurry, distorted hands, extra fingers, melted face, watermark, subtitles, logo, text overlay, jitter, shaking camera, deformed`. Keep it short.

**Element Library + Binding (1.x–2.x):** 3–4 reference images per character (front, side/profile, three-quarter), 1080p+, even lighting, no text/watermarks, clean background, centred subject. Enable "Bind Elements" in Image-to-Video settings. **Elements 3.0 (Omni):** a character element takes a 3–8s video (appearance + voice) or up to 4 multi-angle stills + optional 5–30s voice binding; define once, tag in prose (`@Grace picks up the folder`). Warning: enabling elements/references can visibly degrade image quality — use only when consistency actually matters.

**Motion Brush:** animate up to 6 regions of one image independently; the text prompt MUST match the brush motion (brush a river flowing + write "stagnant pond" = the model tears itself apart). **Motion Control (2.6 Pro):** copy motion from a reference video (dance, martial arts, gait); prompt then covers subject only.

**Failure fixes:** camera drift → "locked static frame" · prompt melts → cut to model element count · face changes → Element Library + Bind · negatives ignored → rewrite "no X" as "X" in the negative field · brush artifact → align verbs with brush direction · 3.0 collapses multi-shot → explicit `Shot N (start-end s)` boundaries with different framing/angle · lip-sync drifts → P2 + P4 · wrong voice → P3 · quality drops with elements → strip to essential refs only · two similar characters blend → separate element/label per character · fast-motion morphing → generate in slow motion, speed up in post · music despite "no music" → `generate_audio` off, add sound in post.

---

## Veo — essentials

**Versions:** Veo 3 (native audio, 4/6/8s clips) · Veo 3.1 (image-to-video with First Frame, improved audio, reference ingredients, stronger motion coherence). Dialogue budget: max 8s of spoken audio per clip.

**Prompt structure:** `[Subject/Action] + [Environment/Setting] + [Camera/Shot/Lens] + [Lighting/Atmosphere] + [Style/Quality] + [Audio] + [Duration]`. Sweet spot 50–200 words; shorter = more latitude, longer = tighter control but higher contradiction risk. Lead with subject and camera.

**Dialogue syntax (critical):** double quotes + lead-in verb: `A woman says, "Welcome to the future."` / `He whispers, "Don't move."` Colon form often more reliable: `A woman says: "Welcome to the future."` Voice modifiers before the verb: `He says in a weary voice, "We are fine."` Keep lines short — cram too many words into 5s and delivery speeds up unnaturally (max 8s of speech; test by reading aloud).

**SFX syntax:** `SFX: thunder cracks in the distance` / `Audio: rain on tin roof, distant traffic, one slow breath` / `(a loud thunderclap)` / `(key turning in a lock)`. Use `Audio:`, `Says:`, `SFX:` labels so the model knows audio should be generated.

**JSON prompts (unique to Veo):** structured schema — `version`, `output` (duration_sec, fps, resolution, aspect_ratio), `global_style` (look, color, mood, reference), `continuity` (characters with id + description, props, lighting_constant), `scenes[]` (id, start, end, shot {type, framing, camera}, action, environment, lighting, audio). Use JSON for multi-scene generations, strict character continuity, or when mood words bleed into object colours. Prose is faster for simple clips.

**Image-to-video (3.1):** static image = First Frame. Describe only motion, camera, light change, audio. Add "maintain the subject from the first frame".

**Reference ingredients (3.1):** multiple reference images tagged in prose: "The character from reference_1 walks into the location from reference_2 holding the object from reference_3."

**Failure fixes:** dialogue speeds up → cut the line to fit 8s · audio missing → add explicit `Audio:`/`SFX:`/`Says:` labels · camera ignored → lead with camera ("Wide aerial shot" first) · character colour changes with mood words → switch to JSON, lock character in continuity block · lip-sync off → check lead-in verb, prefer colon form · prompt too long / cherry-picked → compress to 50–100 words or switch to JSON.

---

## Output formats

Choose the format the request actually asks for. Default to **A** if unclear.

- **A. Single prompt.** One ready-to-copy prompt for one generation. Lead with model name + parameters in a short header.
- **B. Multi-clip prompts.** Sequence of self-contained prompts, each repeating the full identity / style / continuity block (U7 — every clip is a new intern with memory damage).
- **C. Storyboard.** Table — Time, Shot, Function, Action, Camera, Light, Sound, Emotion. Every row is a 14-field shot card from `dramaturgy.md` §11, compressed.
- **D. Prompt audit.** Given a user prompt: What works · What breaks generation · Missing direction · Continuity risks · Model-specific mismatches · Stronger version (rewritten prompt).
- **E. Director treatment.** Core idea, Emotional arc, Visual motif, Rhythm, Camera language, Lighting, Sound, Ending image. (Treatment ≠ prompt.)
- **F. JSON (Veo only).** Structured scene-by-scene continuity. See `veo.md` §6.

Default output language follows the user. The final AI prompt itself goes in English unless the user asks otherwise — Seedance, Kling, and Veo all perform better in English.

## Gates — run before anything ships

**Six-point dramaturgy check** (`dramaturgy.md` §15): (1) scene formula complete? (2) every shot passes the three-detail check? (3) every shot does one of the three jobs? (4) motivated reason for every camera move? (5) spatial geometry readable? (6) five anchors named? If any answer is no, fix before sending. Step 2 is the most violated.

**Three-detail audit** (`universal-rules.md` §13): each shot must carry environmental pressure + physical micro-action + sound or visual motif. Zero = fix before sending. One = ask whether it can be two without bloat. Strongest prompts have all three on every shot.

## Common failures — quick fixes

| Failure | Fix |
|---|---|
| One continuous take instead of montage | Explicit "Cut to" markers; "multi-shot sequence with visible hard cuts. Do not generate a single continuous take." |
| Character face changes between shots | Repeat the full identity block at each shot boundary; use `@img1` / Element Binding / `[Character A:]` |
| Object disappears mid-scene | Name the object in every shot's continuity block; anchor it in the final image |
| Weak drama, scene feels flat | Apply the Details Law per shot; check the beat map — the Crack or Impact is missing |
| Messy random cuts in fast montage | Sketch the geography in one sentence first; keep the screen-plane map through every cut |
| Dialogue too fast (Veo) | Cut the line to fit 8s of natural speech |
| Melting hands / extra fingers | Positive anatomy phrasing ("anatomically correct hands with clear finger separation"); Kling negative field: "distorted hands, extra fingers" |
| Lighting drifts between clips | Repeat the lighting recipe verbatim in every clip's continuity block |
| Model ignores camera instruction | Lead the prompt with camera (Veo); one move per shot; Fincher rule — give the move a reason |
| Weird AI-looking faces | Seedance 2.5 realistic-human formula + "retaining real fine pores and skin texture"; avoid "hyperrealistic 8k" |
| Twins / face-blending | Per-subject binding + explicit differentiation (clothing colours, hairstyles, features distinct; "no identical clones in the background") |
| Random subtitles / unwanted BGM | Seedance 2.5: "Pure video, no subtitles, no background music" (reliable); other models: state it in the audio block + negative field |
| Objects appear too early in an extension | Flag source-only materials: "<X> must not appear early in the backward extension" |

Full failure catalogue + cross-model skeletons: `references/fixes-and-skeletons.md`.

## Output checklist

- Scene formula named (desire + obstacle + geometry + gaze + rhythm) before any prompt text.
- Every shot carries environmental pressure + micro-action + sound/motif (three-detail audit passed).
- Every shot does one of the three jobs; no filler shots.
- Camera moves all motivated ("what changed?"); one primary move per shot; lens stated.
- Character identity block repeated verbatim in every clip; final image named.
- Model picked from the selector; model file re-read before finalising; syntax matches the model (markers, negative-field rules, dialogue protocol).
- Six-point dramaturgy check passed; prompt is in English unless the user asked otherwise.
- Output format matches the request (A–F); model + parameters in the header.

## Reference files

- `references/dramaturgy.md` — the mandatory layer: scene formula, Details Law, Murch Rule of Six, three-jobs rule, five anchors, blocking, staging, environment, three-layer storyboard, 14-field shot card, rhythm ladder, worked guilt example, dramaturgy check.
- `references/universal-rules.md` — U1–U14 for every model: skeleton, weight-at-start, show-don't-tell, lens language, character anchor, contradictions, duration discipline, final image, three-detail check, reference roles, priority declaration.
- `references/seedance.md` — Seedance 1.0–2.0: versions, CLI params, 6-step formula, 11-block production skeleton, 5s rhythm template, multi-shot syntax, anti-mush guard, `@img1` syntax, 9 camera presets, negatives, image-to-video rule, audio, failure modes, 15s worked example.
- `references/seedance-25.md` — Seedance 2.5 production reference (official guides 2026-07-31): prompt formulas, `() < > {} ` markers, 50-slot reference discipline, stages + end states, anti-collapse skeleton, realistic-human formula, camera language, transitions, physics, editing, extension, Ultra Long, blockout/green screen, storyboard grids, economics, three official worked examples.
- `references/kling.md` — Kling 1.6–3.0: versions/element limits, Kling 3.0 five-layer structure + P1–P4 dialogue protocol, prompt formula + length by model, negative-field rule, Element Library/Binding, Motion Brush, Motion Control, image-to-video rule, failure modes, skeletons.
- `references/veo.md` — Veo 3/3.1: dialogue syntax, SFX syntax, JSON prompt schema, image-to-video, reference ingredients, failure modes, skeletons.
- `references/role-modes.md` — Director / Screenwriter / Editor modes, triggers, mindsets, output formats, shot-function taxonomy.
- `references/animatic-keyframes.md` — keyframe cards, density ladder, composing stills that read as motion, emotion without faces, keyframe-to-image-prompt method, worked 30s race board.
- `references/race-and-speed.md` — race/drift/chase/speed grammar: core laws, four schools, selling speed in one frame, faceless storytelling + captioning, the race ritual + 5 shot families, camera grammar, light/colour, sound/rhythm, 30s beat map, anti-fake guard.
- `references/patterns-and-genres.md` — montage patterns (escalation, anxiety, discovery, catastrophe, commercial product drama, music-video loop), genre modules (domestic tragedy, music video, commercial, psychological drama, action, race/speed, fashion, UGC/social), multi-clip story structure, choosing the story arc.
- `references/fixes-and-skeletons.md` — continuity checklist, 13 common failures with fixes, cross-model prompt skeletons, default negative constraints, prompt compression order.
- `references/camera-lighting-vocabulary.md` — framing, camera movement, lens language, light sources/direction/quality, colour discipline, sound categories, blocking language, translating uncommon terms, transition vocabulary.
