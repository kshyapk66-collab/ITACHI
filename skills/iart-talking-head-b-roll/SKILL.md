---
name: talking-head-b-roll
description: This skill should be used when the user asks to "add b-roll to a talking-head video", "make a talking head more engaging", "add motion graphics to a spoken explainer", "add b-roll to a course lesson", "add graphics to an ad read or podcast clip", or "overlay graphics on a person talking to camera". Covers transcribing the recording with word timings, deciding per line whether the speaker shows, a graphic overlays them, or a full-frame graphic covers them, drawing each graphic from what is actually said (numbers, comparisons, steps, key words) in JavaScript on a canvas, and rendering the finished MP4 with the original sound, plus the b-roll alone with alpha for an editor.
version: 0.1.0
---

# Talking-Head B-Roll

The user's recording is already good: the words and delivery are final. A talking head alone is dull to watch, so the film's job is to decide, for each stretch of speech, what the picture shows. The voice never stops; only the picture changes.

## When to use

- A recording of a person talking to camera — talking head, spoken explainer, course lesson, ad read, podcast clip — that needs to be more engaging to watch.
- Adding b-roll or motion graphics over a talking head, with the original audio untouched.
- Delivering the b-roll layer alone with alpha (ProRes 4444 / VP9) for an editor in Premiere Pro, Resolve, or Final Cut.

The recording is never cut, moved, cropped or scaled. Everything you make is a layer drawn above it: transparent where the speaker should show, opaque where a graphic covers them. `scripts/render.mjs` lays that layer over the recording and keeps its sound.

Make it in one go: don't ask questions the recording or a sensible default answers, and list what you chose when you deliver. Work in a folder that holds the recording and run the scripts from there; outputs land there. Below, `<skill>` is this skill's folder (the one holding this file).

## 1. Transcribe

```bash
node <skill>/scripts/transcribe.mjs talk.mp4            # → transcript.json, and prints every line with its start and end
```

It prints the video's size, frame rate and length (they go into the page) and the transcript split at sentence ends, with every word timed in `transcript.json`. Read the whole transcript before deciding anything. It uses local whisper.cpp when installed, otherwise `ELEVENLABS_API_KEY`; with neither, it prints how to set one up. Pauses come from the audio itself, so the gaps between sentences are where the speaker actually stops; times inside a sentence are within a few tenths of a second. A transcript can mishear a figure: if one doesn't add up with the rest of what is said, keep it off screen and say so when you deliver.

## 2. Plan: three treatments

**A. Speaker.** The video alone, nothing over it. Use where the person is the point: the opening line, a personal opinion or story, an emotional beat, the call to action, the closing line.

**B. Overlay.** The video stays visible; a transparent motion layer sits on top: a keyword or short phrase, a number counting up, an icon, an arrow, a logo, a short list building item by item. Use when a line has one concrete thing worth seeing while the speaker is still worth watching. Keep overlays toward the edges and the top or bottom third, where they will not sit on the speaker's face. One idea on screen at a time; it leaves when the line moves on.

**C. Cover.** An opaque full-frame motion scene hides the speaker while their voice carries on. Use when the line is better shown than said by a face: numbers and comparisons, a process or sequence of steps, how something works, a product or interface, anything with three or more parts. The motion should explain the line, not decorate it.

Split the transcript into lines at sentence or clause ends. Give each line A, B or C with a one-sentence reason, and say what B or C shows. Then check the rhythm:

- Open on A, so the viewer meets the person; close on A.
- No stretch of A longer than about 8 seconds; break it with B or C.
- A C stretch runs about 3–8 seconds; return to the speaker between C stretches so the film does not become a slideshow with a voice-over.
- Plan treatment changes at line boundaries and overlay reveals at the words they illustrate; choose which elements lead or synchronize using the timing rules below.
- Prefer fewer, clearer treatments over a change every line.

### Visual timing: decide per beat

Choose timing for each meaningful element, not once for the entire B-roll layer. Record its spoken word/phrase, timestamp, timing choice and a short reason in the plan:

| Timing | Use for | Clock |
| --- | --- | --- |
| Lead by about six frames | Context the eye can prepare: axes, cards, objects, process structure | `s.now` |
| Sync to the relevant word | New key facts: amounts, percentages, prices, ranks, final chart values | `s.audioNow` |
| Wait for the reveal | Punchlines, negations, withheld answers and conclusions | `s.audioNow`, gated at the revealing word or phrase |

For "revenue grew 30%," bring in the chart structure early, then make 30% readable and land the final bar value together on "30%." Synchronization means the information is readable or settled, not merely that a long fade/count-up has started. Preparatory motion can start earlier, but must not reveal the answer early. Previously stated values can remain visible as context.

Keep `SCENES.from/to` and word anchors in original transcript seconds. The template advances the structure clock by `VISUAL_LEAD_FRAMES / FPS` (default six frames: 240 ms at 25 fps, 200 ms at 30 fps). `s.now`, `t`, `s.in` and `s.out` follow that clock; `s.audioNow` remains actual playback time. Gate each synchronized fact with `s.audioNow >= wordStart`. Do not shift anchors as well, or retime the completed layer in the editor. Use `VISUAL_LEAD_FRAMES = 0` for exact-sync requests; within a mixed scene keep factual and withheld content on the audio clock.

Keep the recording, audio, captions and film length unchanged. Check that a shifted scene exit does not hide a synchronized reveal or cut its readable hold short; extend/replan that scene and its neighbor when needed. Preserve a speaker-only opening and closing. Listen around the anchors: estimated word times are not guaranteed frame-accurate. This is an editorial default informed by our sample review, not a universal perceptual rule.

For comparison, keep the visuals fixed and review with sound. `scripts/compare-timing.py` is only the older whole-layer shift experiment: feed it a zero-lead baseline alpha layer, never a selectively timed or already advanced layer. It cannot validate these per-element choices.

Full burned-in captions are not part of this: add them only when the user asks. A B overlay's text is a few key words, not the sentence being spoken.

Text on screen uses words the speaker actually says, or numbers and names from the transcript or the user's materials. Do not invent figures, claims or quotes.

## 3. Build the page

Copy `<skill>/templates/b-roll.html` next to the recording as `page.html` and set:

- `VIDEO`, `W` × `H` (the video's shape: 1920 × 1080, or 1080 × 1920 for vertical; a 4K file can keep a 1920 × 1080 page), `FPS`, `DURATION`, from what `transcribe.mjs` printed.
- `FACE`: where the speaker's head is (with hair, and a little room around it), as fractions of the frame. `node <skill>/scripts/render.mjs page.html face --stills 2s,20s --face` shows the recording with the box; adjust until it holds the head in every still.
- `SCENES`: one entry per B or C stretch, `{ from, to, kind: 'overlay' | 'cover', draw }`, times taken from the word timings in `transcript.json`. Everything not in a scene is A. Two scenes can meet (one's `to` is the next one's `from`); a sliver of the speaker between them reads as a flicker.
- One `draw(t, s)` per scene, written for what that line says. The template's two (a keyword card and a synchronized number) show the structure, not the look. `s.in` and `s.out` give the entrance and exit; `s.now` is the advanced structure clock; use `s.audioNow` and the original word anchor for synchronized facts and withheld reveals.

Surfaces default to LIGHT. Go dark only when (a) the user or brand explicitly asks for it, or (b) the subject inherently lives on a dark surface (terminal/code, night sky, cinema). Neon-on-black is the cliché default of every AI video; picking it unprompted is a design failure.

Fonts: one Google Fonts `<link>` per family with the weights you use, and every face you draw with listed in `FONTS`, so nothing renders in a fallback font (rendering needs network access to load them).

## 4. Check it

```bash
node <skill>/scripts/render.mjs page.html --check                 # the plan against the transcript and the pixels
node <skill>/scripts/render.mjs page.html film.jpg --sheet 1      # the whole film, one frame a second, over the recording
node <skill>/scripts/render.mjs page.html shot --stills 12s,20s   # full frames, to read text and spacing
```

`--check` must pass: every cover hides the speaker completely once it is in, no overlay reaches into `FACE`, every original speech anchor falls between words (the displayed graphic may lead it), nothing is drawn outside a scene, no text runs off the frame or onto other text. It warns when text sits within 3% of the frame's edge, where some players crop. It also prints the timeline with what is said in each stretch and warns about rhythm (a long stretch of only the speaker, a cover shorter than 3 s or longer than 8 s, covers back to back, not opening or closing on the speaker); a warning can stand when you have a reason, so say it.

It can't tell whether a graphic says what its line says, whether text is legible, or whether it runs off its card or across a line of a chart: look at the sheet for the flow and at stills of every scene for the text. Fix and look again until it holds up.

## Output checklist

- The recording is untouched — never cut, moved, cropped or scaled; audio and length unchanged.
- Every line has a treatment (A/B/C) with a one-sentence reason; opens and closes on A.
- No stretch of A longer than ~8s; every C stretch 3–8s; speaker returns between C stretches.
- Overlays stay out of `FACE` and toward the edges / top or bottom third; one idea on screen at a time.
- Per-element timing recorded (lead ~6 frames / sync to word / wait for reveal); facts gated on `s.audioNow`, never revealed early.
- On-screen text uses only words, numbers and names from the transcript or the user's materials — nothing invented.
- `--check` passes; the contact sheet and per-scene stills have been eyeballed for legibility and fit.
- Surfaces are light unless the user/brand asked for dark or the subject inherently lives on dark.

## Deliver & verify (check → stills → MP4)

> **Packaged helper** (`scripts/`): `scripts/render.mjs` is the renderer and checker — see the commands below. `scripts/compare-timing.py` is only the older whole-layer shift experiment (zero-lead baseline alpha layer only); it cannot validate per-element timing choices.

**Output contract:**
- Deliverable = the finished `film.mp4` (recording + b-roll layer + original sound), the `page.html` (open it in a browser to play the film with sound and scrub through the scenes), and the plan as a short table: time, what is said, treatment, what is on screen.
- Plus the alpha layer when the user edits in Premiere Pro, DaVinci Resolve or Final Cut: `b-roll.mov` (ProRes 4444, ~5 MB/s at 1080p) goes on the track above the recording, starting at 0; `b-roll.webm` is the same as VP9 with alpha, small, for browsers and OBS.

**Verify loop — check → sheet → stills → encode.** Cheap checks first, full encode only once the plan holds up.

```bash
node <skill>/scripts/render.mjs page.html --check                 # must pass before anything else
node <skill>/scripts/render.mjs page.html film.jpg --sheet 1      # whole film, one frame a second, over the recording
node <skill>/scripts/render.mjs page.html shot --stills 12s,20s   # full frames, to read text and spacing
# inspect the sheet for flow (rhythm, treatment changes at line boundaries)
# inspect stills of every scene for text: legible, on its card, not running off the frame or onto other text
```

```bash
# Only after --check passes and stills read clean:
node <skill>/scripts/render.mjs page.html film.mp4        # the finished film
node <skill>/scripts/render.mjs page.html b-roll.mov      # b-roll alone with alpha: ProRes 4444
node <skill>/scripts/render.mjs page.html b-roll.webm     # the same as VP9 with alpha
```

**Before you finish:**
1. `--check` passes — covers hide the speaker fully, no overlay in `FACE`, anchors between words, nothing drawn outside a scene, no text off-frame or overlapping.
2. Contact sheet shows the intended rhythm (opens/closes on A, no A stretch over ~8s, C stretches 3–8s, no back-to-back covers without reason).
3. Every scene's stills read cleanly — text legible, on its card, inside the frame; graphics say what their line says.
4. `film.mp4` renders with the original sound and unchanged length; the plan table lists what you chose that the user didn't ask for.
5. Any misheard figure was kept off screen and flagged on delivery.

Needs: Node 18+, `npm i playwright-core` in the working folder or any folder above it (or in the skill's own folder or above), ffmpeg, Chrome (or `npx playwright install chromium`), and whisper.cpp or an ElevenLabs key for the transcript.

## Reference files

- `templates/b-roll.html` — the canvas page template: copy next to the recording as `page.html`, set `VIDEO` / `W` × `H` / `FPS` / `DURATION` / `FACE` / `SCENES`, one `draw(t, s)` per B or C stretch (keyword card + synchronized number examples included).
- `scripts/transcribe.mjs` — transcribes the recording (local whisper.cpp, else ElevenLabs) into `transcript.json` with per-word timings, split at sentence ends.
- `scripts/render.mjs` — the renderer and checker: `--check` (plan vs transcript vs pixels), `--sheet` (one frame a second), `--stills` (full frames), `face` stills for tuning `FACE`, and the `film.mp4` / `b-roll.mov` (ProRes 4444) / `b-roll.webm` (VP9 alpha) renders.
- `scripts/compare-timing.py` — older whole-layer shift experiment only: feed it a zero-lead baseline alpha layer, never a selectively timed or already advanced layer.
- `scripts/timing.test.mjs` — tests for the timing logic in the template/render pipeline.
