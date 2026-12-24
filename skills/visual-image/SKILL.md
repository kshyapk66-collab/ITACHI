---
name: visual-image
description: Use this skill when the user asks to write image prompts for Nano Banana (NB2/NBP) or GPT Image 2.5 (Flare/Sunburst) — blog covers, slides, posters, product shots, UI mockups, storyboards, character sheets, edits, colourisation, style transfer, vision analysis, image-to-prompt, multi-panel grids, ecommerce product photography, fashion editorial, food/beverage ads, cinematic portraits. Also for keyframes and character sheets that feed the video pipeline (use visual-video to animate them). Do NOT use for video (use visual-video), 3D models, audio, or non-image tasks.
version: 0.1.0
---

# Image Prompting — Nano Banana & GPT Image 2.5

> Source: Serge Shima — [smixs/visual-skills](https://github.com/smixs/visual-skills), CC BY 4.0 (attribution required). Distilled 13 Nov 2026. Model syntax verified against official Google and OpenAI docs, July–Aug 2026.

This skill writes image prompts. It does not generate images. Output is: model name + quality / size / aspect ratio + the prompt itself.

> **Honest limit for this account:** this skill writes prompts only — it does not generate images. Use the prompts on the user's PC or other tools that run Nano Banana / GPT Image. Never claim an image was generated here.

## When to use

- Any still-image prompt: covers, slides, posters, product shots, UI mockups, infographics, edits, style transfer, character sheets, storyboards, keyframes for the video pipeline.
- The user attaches an image and asks to recreate, match, decompose, or transfer its style (load `references/vision-decomposer.md`).
- The image must pass as a real photograph, or the user says the result "looks AI" / "too glossy" / "not like the reference" (load `references/de-slop.md`).
- Character continuity across a series (load `references/characters.md`).

## Route first

- **Motion, clips, montage**: use the sibling `visual-video` skill. This skill's storyboard and keyframe outputs feed it.
- **No idea or script yet** (user wants a concept or ad scenario, not a picture): the sibling `creative-director` skill is NOT in this repo and is not installed — note it and work from whatever brief the user gives; do not chase it.
- **A concrete image is needed**: this skill. Continue below.

## Mandatory reading order — do not write a prompt without this

1. **`references/models.md`** — always first. Decide Nano Banana vs GPT Image 2.5. The choice changes the prompt syntax fundamentally.
2. **One model file** — `references/nano-banana.md` or `references/gpt-image.md`. Non-negotiable; skipping it is the single biggest cause of weak prompts.
3. **`references/golden-rules.md`** — always after the model file. Universal rules for both models.
4. **Task files, only if they match** — `text-rendering.md` (text/infographic/diagram/multilingual) · `editing.md` (object removal, lighting swap, colourisation, restoration, localisation) · `characters.md` (character continuity) · `de-slop.md` (kill the "AI look") · `slides.md` (presentation slides) · `storyboards.md` (sequential narrative) · `structural.md` (sketch → final, wireframes) · `dimensional.md` (2D → 3D, floor plans, isometric) · `vision-decomposer.md` (image-to-prompt / style transfer from an attached image) · `multi-panel.md` (grids, collages, storyboard sheets in ONE image) · `patterns/*.md` (industry templates: ecommerce, fashion-editorial, food-beverage, portrait-cinema, poster-illustration, character-design, ui-social).
5. **`references/creative-direction.md`** — production language: lighting design, camera/hardware, colour grading and film stock, materiality and texture.
6. **`references/prompt-framework.md`** — structuring a complex prompt: element checklist, detail modes, parameterised templates, output structure.

---

## Model picker

| Task | Model |
|---|---|
| Real place/object (with grounding) | **Nano Banana** (NB2/NBP) |
| Complex scene with physics/composition | **Nano Banana Pro** |
| Long horizontal/vertical formats (1:8, 8:1, 4:1) | **Nano Banana** (only NB does extremes) |
| Cheap mass generation | **Nano Banana 2 Lite** or **GPT Image 2.5 Flare** (`quality: low`) |
| Photorealism with fine typography/UI | **GPT Image 2.5** |
| Precise editing with preservation (try-on, swap, weather) | **GPT Image 2.5** (best identity preservation in edits) |
| Small dense text in frame | **GPT Image 2.5** (`quality: high`) |
| Brand print / posters with EXACT TEXT | **GPT Image 2.5** |
| Storyboards, comics (sequence) | **Nano Banana** (extreme ratios + thinking) |
| Storyboard with typography focus | **GPT Image 2.5** |
| Style transfer without mentionable reference images | **GPT Image 2.5** (concrete visual targets) |
| Render from 14+ references | **Nano Banana Pro** (up to 14) or **GPT Image 2.5** (up to 16) |

**Inside GPT Image 2.5:** Flare (`gpt-image-2.5-flare`) = fast default, quality above GPT Image 2 at ~50% lower latency; Sunburst (`gpt-image-2.5-sunburst`) = base model for precision edits and campaign quality. Same prompt rules. Drafts on Flare, finals on Sunburst only where Flare falls short. GPT Image 2 and older are migration-only — do not use in new prompts.

**Costs (guide):** NB2 Lite ~$0.034/img (1K only) · NB2 ~$0.04/img · NBP ~$0.15/img · GPT Image 2.5 low ~$0.01 (1K) · medium ~$0.024 · high ~$0.09 · xhigh ~$0.16 · max ~$0.36. Flare and Sunburst cost the same.

---

## Nano Banana — essentials

**Tiers:** NB2 Lite (`gemini-3.1-flash-lite-image`, fastest/cheapest, 1K only, drafts + mass batches) · NB2 (`gemini-3.1-flash-image`, default workhorse: Pro features — text, 4K, grounding, consistency — at Flash speed) · NBP Pro (`gemini-3-pro-image`, top tier: complex multi-layer scenes, max reasoning/control).

**Prompt style:** natural language, 1–2 paragraphs. Order helps: Subject + Action + Location/context + Composition + Style. Never write tag soup ("cool, modern, 4k, cinematic").

**Do NOT write:** numeric lens parameters — `50mm`, `85mm`, `f/2.8`, `ISO 400` — NB ignores them. Use descriptions instead ("shallow depth of field", "wide-angle distortion").

**Image grounding (NB2 only):** NB2 searches real images online before generating — architecturally accurate specific locations, correct animal/plant species. Works for buildings, bridges, squares, animal/plant species, insects. Does NOT work for specific people. Prompt: "Generate a cinematic, golden-hour photograph of [SPECIFIC REAL PLACE]. Ensure the architectural details, the spire, the surrounding square, and the landscape are accurate to reality."

**Extreme aspect ratios (NB2 only):** 1:8, 8:1, 1:4, 4:1 — banners, scrolls, comic strips. Standard: 1:1, 3:2, 2:3, 3:4, 4:3, 4:5, 5:4, 9:16, 16:9, 21:9.

**Thinking mode:** on by default; NBP cannot disable it. NB2 has `thinking_level: minimal | high` (default `minimal`) — raise to `high` for unclear results needing reasoning, complex infographics with spatial logic, grounding + spatial reasoning together.

**Multi-reference limits:** high-fidelity objects — Lite 14, NB2 10, NBP 6 · character-consistency refs — Lite none, NB2 4, NBP 5 · style refs — NBP 3 only. Index with roles: `[Image 1: face] [Image 2: outfit] [Image 3: background] Combine: face from Image 1, outfit style from Image 2, setting from Image 3. Match lighting and perspective.`

**JSON for complex scenes (5+ elements):** `{"subject": {...}, "photography": {"angle", "shot_type", "aspect_ratio"}, "background": {...}}`.

**Editing:** conversational, no masks — "Remove [OBJECT]. Fill with [LOGICAL REPLACEMENT] matching surroundings. Keep [PRESERVED ELEMENTS] exactly the same." One change per iteration; the Interactions API stacks up to 3 consecutive edits without losing the source. Rule: edit, don't re-roll — 80% right means ask for a targeted change, not a new generation.

**Text rendering:** SOTA across 100+ languages; fonts can be named ("Century Gothic 12px", "Brush Script", "Impact"). Multi-language in one frame works. Hack for complex text: first ask the model to **write the text**, then a separate prompt to "insert this text into the image".

**Resolution/cost workflow:** variants on `0.5K` flash (or NB2 Lite at 1K) → select → re-render winner at `2K`/`4K`. In the API `image_size` is written with capital K (`1K`, `2K`, `4K`) — `1k` is rejected. `512px` exists only on NB2; Lite is 1K only. Without a size the model matches the input, otherwise 1:1.

**Keyframes for video (NB is the image layer before the motion layer):** fix everything critical on the still BEFORE animation — identity, composition, aspect ratio, visible text, product state. A video model amplifies any ambiguity in the still. Character sheet / hero frame: approve one reference frame, all video prompts refer to it. Aspect ratio must be the target from the start (a vertical video needs a 9:16 still, not a post-animation crop). Handoff to the video model is a **motion brief**, not a re-description: camera movement, subject movement, background movement, duration, framing lock, forbidden changes. Downstream: Veo 3.1, Kling 3.0, Seedance 2.0/2.5, Gemini Omni Flash (10s clips).

**Known failures:** hands and faces still drift (fingers, joints, likeness drift) — explicit anatomy instructions + refs + re-rolls; reports say NBP holds faces worse than NB2. Small text blurs at 1K — dense text needs 2K+ or GPT Image 2. Infographics can contain factually wrong data — always verify numbers; grounding helps but does not guarantee. Tendency to overcooked HDR / oversaturation — ask for "natural contrast, no HDR look". SynthID invisible watermark on all generations.

**When to switch NB2 → NBP:** NB2 fails a complex multi-layer prompt · need max references split by role (6 objects + 5 character + 3 style) · photoreal with very fine materials/light. NBP is slower and pricier, and sometimes worse on portrait faces — test both for a portrait series.

---

## GPT Image 2.5 — essentials

**The 5-slot template** (GPT Image 2.5 responds strongest to labelled sections; format is free — short prompt, paragraph, JSON-like, or tags all work):

```text
Scene: location, time of day, background, environment
Subject: primary focus — who or what is central
Important Details: materials, textures, lighting, camera angle, mood, composition
Use Case: editorial, product mockup, UI, poster, infographic
Constraints: what must NOT change/appear (no watermarks, preserve face, no extra text)
```

"The fifth slot is where most mediocre prompts fail silently." Without explicit constraints the model drifts.

**Anti-slop rules:** vague praise degrades the result. Never write: stunning, incredible, epic, gorgeous, masterpiece · style-tags like "minimalist brutalist luxury photoreal" (write the concrete facts instead: "cream background, heavy black sans-serif, asymmetrical type block, one hero object, generous negative space") · "like an Apple ad" (describe the visual properties instead) · mood language that drowns functional requirements ("image must contain a transit kiosk" stated directly).

**Quality — five-step scale** (`low` · `medium` · `high` · `xhigh` · `max` + `auto`; NOT a rename of GPT Image 2's three levels — do not map 1:1): `low` = high-volume/previews/drafts · `medium` = **default** · `high` = small/dense text, infographics, portraits, identity-sensitive edits, brand assets · `xhigh` = fine textures, print-ready · `max` = maximum fidelity, only when `xhigh` failed a specific requirement. Start at `medium`; step up only when it fails, step down to check latency. Change one parameter at a time: quality first, then the prompt rewrite.

**Sizes:** max edge ≤3840px · both sides multiples of 16 · aspect ratio max 3:1 · total pixels 655,360–8,294,400 · `size: auto` or custom `WIDTHxHEIGHT`. Common: portrait 1024×1536 · landscape 1536×1024 · square 1024×1024 · 2K 2048×2048 / 2048×1152 · 4K 3840×2160 / 2160×3840. `background`: `auto` | `opaque` | `transparent` (transparent needs PNG/WebP — verify the real alpha channel, not a painted background). Extremes like 1:8/8:1 are NOT possible (3:1 limit) — go to Nano Banana.

**Text in image:** literal text in `"..."` or ALL CAPS · state how many times it must appear ("render the tagline exactly once") · font, size, colour, position explicit · spell out complex words and brands letter by letter · protect with "no extra text, no duplicate text, no watermarks" · unreadable small text: "100 percent readable and physically believable" · small/dense/multi-font → `quality: high` minimum; print-ready dense typography → `xhigh`.

**Editing — two-column logic** (endpoint `images.edit` or `openai/gpt-image-2.5-flare/edit` / `...-sunburst/edit`; Sunburst for edit-heavy pipelines):

```text
Change: [single concrete change]
Preserve: face, identity, pose, lighting, framing, background, geometry, text, layout
Constraints: no extra objects, no redesign, no drift
```

Rules: **one edit per iteration** · repeat the preserve list every iteration · surgical edits: explicitly list what NOT to touch (saturation, contrast, layout, arrows, labels, camera angle) · input fidelity always high · optional mask for pinpoint edits. Patterns: virtual try-on ("Change garments only. Preserve exact face, body shape, pose, hair, expression, background, camera angle…") · object removal ("Remove [X]. Do not change anything else.") · lighting/weather swap (change ONLY environmental conditions) · interior swap (preserve camera angle, lighting, shadows, context) · translate in place (then verify the translation and leftover source-language words) · sketch-to-render (preserve exact layout, proportions, perspective; no new elements or text).

**Multi-image — up to 16 refs:** index with a ROLE, not just a number: `Image 1: base scene` / `Image 2: jacket reference (apply only the jacket fabric/cut to subject in Image 1)` / `Image 3: lighting reference (apply golden-hour quality from Image 3)`.

**Style transfer:** never abstract ("minimalist", "editorial") — name the reference's concrete visual properties: palette, edge treatment, silhouette, shadow handling, plane logic. Give the reference an explicit role: "use the palette and texture from the input image".

**World knowledge:** GPT Image 2.5 infers context from anchors — "Bethel, NY, August 1969" evokes Woodstock without describing tie-dye and mud; "Tokyo, 1982" evokes neon Shinjuku. Give the era/cultural/genre anchor, then verify clothing, staging, and setting for historical accuracy. One genre anchor only — "Peter Lindbergh + Wes Anderson" = mush.

**Iteration:** start from a clean base prompt · one change per round · on drift, restate invariants · long prompts use labelled sections · character consistency in a series: create one character reference run, reuse the image as input, and repeat the character's defining details in every prompt.

**Result checklist (official docs):** text accurate and readable? Labels/links on diagrams correct? Identity, product shape, labels, reference details not drifted? Edit changed only what was asked? Transparency is a real alpha channel?

---

## Golden rules (both models)

1. **Start with a verb:** Create / Generate / Design / Transform / Convert / Edit — intent before details.
2. **Positive framing:** describe what you WANT. "empty street" not "street with no cars"; "clean background" not "no clutter"; "solo portrait" not "no other people".
3. **Edit, don't re-roll:** image 80% right → request a specific change ("Change lighting to sunset", "Make text neon blue", "Move chart to right third").
4. **Natural language:** "A cinematic wide shot of a futuristic sports car speeding through a rainy Tokyo street at night. Neon signs reflect off wet pavement and metallic chassis." — not "Cool car, neon, city, night, 8k".
5. **Be specific:** "sophisticated elderly woman in vintage Chanel-style suit" not "a woman"; "brushed steel with matte finish" not "shiny"; "#0d3d2d deep emerald" not "dark green"; "right third, bleeding off edge" not "on the right".
6. **Provide context:** the use case steers the model — "for Brazilian gourmet cookbook" → professional plating, shallow DOF; "for executive strategy presentation" → corporate aesthetic.
7. **Quote text exactly:** `"[HEADLINE TEXT]"`, labels `"[Revenue Growth]"`, with weight (bold/thin/extra bold) and position (upper third, centred).

**Cost optimisation (batch work):** Nano Banana — variants on `0.5K` Flash → select → re-render winner at `2K`/`4K`. GPT Image 2.5 — `quality: low` → select → re-render at `medium`/`high`. Cheap scouting → expensive final, in both cases.

**Reference images:** NB up to 14, GPT Image 2.5 up to 16 — always index with each image's role (face / outfit / background / style / lighting). Conversational refinement after generation: "Change the headline color to #3b82f6" · "Add subtle drop shadow to text" · "Increase contrast" · "Soften the background, add blur".

## De-slop — killing the "AI look"

When the result looks glossy, beautified, or "AI": the model's default prior beautifies everything. Fix by escalating deviations in two places (the prompt AND the negative/constraints), banning booster words from positive slots, and replacing adjectives with a **capture pipeline** (camera, lens, light, film stock, process) instead of praise. Add located imperfections (chipped paint, worn fabric, uneven skin texture, dust, scratches) where they belong. Full method: `references/de-slop.md`.

## Character continuity

Lock identity once, reuse everywhere: one character reference run produces the face/look; every later prompt reuses that image as input AND repeats the defining details in text. Multi-character: separate reference per character, each with its own role. Expression/pose/attire/environment changes are edits — one change per iteration, preserve list repeated every time. Full method: `references/characters.md`.

## Prompt framework — detail modes & templates

**Detail modes:** Concise (one sentence, fast iteration) · Standard (1–2 paragraphs, balance of control and flexibility) · Verbose (max detail for complex scenes) · Cinematic verbose (hero shots / campaign centrepieces — add surface wear, micro-textures, atmospheric particles, specular behaviour, fabric drape, contact shadows, environmental reflections, motion cues on top of standard verbose).

**Element checklist:** Subject (mandatory) · Context/use case (mandatory) · Action · Environment · Camera (framing) · Lighting · Mood · Materials · Palette (hex) · Format (aspect ratio). Lens numbers: NB ignores them (describe instead); GPT Image 2.5 accepts "50mm feel" as a high-level look only.

**Parameterised templates:** `{variable, default="value"}` — structure stays stable, only the changing slot varies. Ideal for series: product shots (change product/texture only), character poses (change action/mood only), locations in one style.

## Output format

```text
Model: <nano-banana-2 | nano-banana-pro | gpt-image-2.5-flare | gpt-image-2.5-sunburst>
Quality: <low | medium | high | xhigh | max>   (only for gpt-image-2.5)
Size / Ratio: <e.g. 1536x1024 or 16:9>

Prompt:
<the prompt text, ready to copy>

Notes:
- <anything you inferred or assumed because the user did not specify>
```

For edits, also include an explicit preserve-list (mandatory for GPT Image 2.5, recommended for Nano Banana):

```text
Change: <one concrete thing>
Preserve: <face, pose, lighting, framing, geometry, ...>
Constraints: <no extra objects, no drift, ...>
```

## Final response style

Prefer: ready-to-copy prompts, hex colours, concrete materials, named compositions, model-specific syntax (5-slot for GPT Image, natural prose for Nano Banana).

Avoid: tag soup ("cool, modern, 4k"), vague praise ("stunning, epic, masterpiece" — actively hurts GPT Image 2.5), negative framing ("no people, no cars" — invert to positive), external comparisons ("like Apple ad" — describe the visual properties instead), numerical lens parameters in Nano Banana prompts (it ignores them).

## Output checklist

- Model picked from the picker table and stated in the header (with quality/size).
- Prompt syntax matches the model (5-slot labelled sections for GPT Image 2.5; natural prose for Nano Banana; no lens numbers in Nano Banana).
- Verb first; positive framing; specific subject/material/colour (hex where it matters); text quoted exactly with font/weight/position.
- Edit requests use Change / Preserve / Constraints, one change per iteration.
- Character continuity: reference image + defining details repeated in every prompt of the series.
- Keyframes for the video pipeline: identity, composition, aspect ratio, visible text, and product state fixed on the still; handoff to `visual-video` is a motion brief, not a re-description.

## Reference files

- `references/models.md` — Nano Banana vs GPT Image 2.5 picker: when each wins, syntax differences, costs.
- `references/nano-banana.md` — Nano Banana tiers, prompt style, grounding, extreme ratios, thinking mode, multi-reference limits, JSON for complex scenes, editing, text rendering, resolution/cost workflow, keyframes for video, known failures.
- `references/gpt-image.md` — GPT Image 2.5: 5-slot template, anti-slop rules, five-step quality scale, sizes, text in image, two-column editing logic, multi-image refs, style transfer, world knowledge, iteration strategy, result checklist, use-case templates, migration from GPT Image 2.
- `references/golden-rules.md` — universal rules for both models: verb first, positive framing, edit don't re-roll, natural language, specificity, context, quoted text, cost optimisation, reference images, world-knowledge anchors (era / cultural / genre).
- `references/prompt-framework.md` — task types, universal element checklist, detail modes (concise / standard / verbose / cinematic verbose), output structure, decision tree, examples by type, parameterised templates.
- `references/characters.md` — character consistency: identity locking, viral thumbnails, multi-character consistency, brand assets, expression/pose/attire/environment control.
- `references/creative-direction.md` — studio vocabulary: lighting design, camera & hardware, colour grading and film stock, materiality and texture, creative prompt examples.
- `references/de-slop.md` — killing the "AI look": default prior, escalating deviations, banned boosters, capture pipeline instead of adjectives, located imperfections, sharpness and grading, self-check.
- `references/dimensional.md` — 2D → 3D, floor plans, sketch → 3D concept, 3D → 2D technical, meme conversion, architectural visualisation, product 2D → 3D, quality levels.
- `references/editing.md` — image editing: object removal/addition, lighting control, seasonal/weather, colourisation, restoration, localisation, physics-aware edits, conversational refinement.
- `references/multi-panel.md` — multi-panel compositions: 9-cell grid storyboard, 2×2 editorial portrait grid, 3-panel campaign collage, 4×3 borderless grid, 6-frame cinematic sequence, before/after split, 12-panel storyboard poster, storyboard sheets from a timed scene.
- `references/slides.md` — presentation slides: one slide = one idea, content limits, typography, contrast/colour, whitespace, visual consistency, slide types, layout systems (bento, asymmetric, negative space, split screen, brutalist), futuristic/SaaS style.
- `references/storyboards.md` — storyboards & sequential art: story sequence, commercial/film storyboard, concept art series, sprite sheets, consistency rules, narrative pacing, output control.
- `references/structural.md` — structural control: sketch → final, wireframe → mockup, grid-based assets, pixel art, layout guidance, brand identity systems, composition templates, precision control.
- `references/text-rendering.md` — text rendering & infographics: prompt structure, visual styles, layout types, examples, text-first hack, font control, multilingual/localisation.
- `references/vision-decomposer.md` — vision decomposer: deep decomposition (subject, environment, lighting, tech/cinematography) then prompt synthesis; use whenever the user attaches an image to recreate, match, decompose, or transfer its style.
- `references/patterns/character-design.md` — turnarounds, expression sheets, outfit grids.
- `references/patterns/ecommerce.md` — e-commerce product shots.
- `references/patterns/fashion-editorial.md` — fashion editorial campaigns.
- `references/patterns/food-beverage.md` — food & beverage advertising.
- `references/patterns/portrait-cinema.md` — cinematic portraits.
- `references/patterns/poster-illustration.md` — posters & illustration; also holds the Style DNA + Reject Checklist method (fix a visual style in four lines before generating; judge the returned image against it).
- `references/patterns/ui-social.md` — UI mockups & social media formats.
