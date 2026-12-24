---
name: magic-moment
description: Cut talking-head footage into shareable short clips with burned-in captions and vertical 9:16 reframe, using local ffmpeg.
version: 0.1.0
---

# Magic Moment

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents a local ffmpeg recipe for direct use.

## What it is

Turn talking-head video footage into shareable short clips. The hosted "magic moment" / AI-highlight feature has **no public API**, so this skill is an honest **local ffmpeg implementation** — not the provider's hosted pipeline. It cuts clips, burns SRT captions into the picture, reframes to vertical 9:16 for Shorts/Reels/TikTok, and grabs thumbnail stills. **Highlight selection is manual** (the user picks start/end times) — there is no AI highlight detection here.

This is the most directly usable skill of the batch: everything below runs locally with copy-paste commands.

## When to use

- The user has a long talking-head video and wants a short clip from it (a highlight, a quote, a 30–60s cut for Reels/Shorts/TikTok).
- Burning captions from an SRT file into a clip, reframing a horizontal video to vertical, or pulling a thumbnail frame.
- Do NOT claim AI auto-highlight detection — if the user asks the tool to "find the best moment", say plainly that selection is manual and ask for timestamps.

## Setup & auth

- **No API key, no account, no network needed.**
- Requires `ffmpeg` and `ffprobe` installed and on `PATH` (https://ffmpeg.org/download.html). Verify first:
  ```bash
  ffmpeg -version && ffprobe -version
  ```
  If either is missing, stop and tell the user to install ffmpeg — do not proceed.
- Input/output paths are local files on the machine running ffmpeg.

## API reference (ffmpeg recipes)

All commands below are exact and copy-paste ready. Times accept seconds (`45`, `12.5`) or `HH:MM:SS` (`00:01:30`).

### 1. `probe` — inspect a video (read)

```bash
ffprobe -v quiet -print_format json -show_format -show_streams INPUT.mp4
```

Returns JSON with `format.duration` (seconds), `format.size` (bytes), and the video stream's `width`, `height`, `r_frame_rate` (fps, e.g. `30/1`), and `codec_name`. Always probe before cutting so you know the duration and resolution.

### 2. `cut_clip` — cut a clip (write)

Basic cut (re-encode, accurate seek — `-ss`/`-to` go **before** `-i`):

```bash
ffmpeg -y -v error -ss START -to END -i INPUT.mp4 \
  -c:v libx264 -preset veryfast -crf 23 \
  -c:a aac -movflags +faststart OUTPUT.mp4
```

Use `-t DURATION` instead of `-to END` when the user gives a length rather than an end time — never both:

```bash
ffmpeg -y -v error -ss 30 -t 45 -i INPUT.mp4 \
  -c:v libx264 -preset veryfast -crf 23 \
  -c:a aac -movflags +faststart OUTPUT.mp4
```

With SRT caption burn-in — append the `subtitles` filter (escape `\`, `:`, and `'` in the path with a backslash, and use the absolute SRT path):

```bash
ffmpeg -y -v error -ss 30 -t 45 -i INPUT.mp4 \
  -vf "subtitles=/absolute/path/captions.srt" \
  -c:v libx264 -preset veryfast -crf 23 \
  -c:a aac -movflags +faststart OUTPUT.mp4
```

Vertical 9:16 reframe for Shorts/Reels/TikTok — center-crop first, then captions:

```bash
ffmpeg -y -v error -ss 30 -t 45 -i INPUT.mp4 \
  -vf "crop=ih*9/16:ih,subtitles=/absolute/path/captions.srt" \
  -c:v libx264 -preset veryfast -crf 23 \
  -c:a aac -movflags +faststart OUTPUT.mp4
```

Optional output width (height auto, keeps aspect): add `scale=WIDTH:-2` to the filter chain, e.g. `-vf "crop=ih*9/16:ih,scale=1080:-2"`.

Filter order matters: `crop` → `subtitles` → `scale`. The output directory is created if needed; `-movflags +faststart` makes the MP4 streamable. Encoding settings: `libx264`, preset `veryfast`, CRF `23`, audio `aac`.

### 3. `extract_thumbnail` — grab a still frame (write)

```bash
ffmpeg -y -v error -ss 1 -i INPUT.mp4 -frames:v 1 -q:v 3 THUMBNAIL.jpg
```

`-ss 1` is the timestamp (seconds or `HH:MM:SS`, default `1`); `-q:v 3` is high-quality JPEG.

## Workflow

1. Read first: `probe` the source video and confirm duration/resolution with the user, then get the exact clip start/end (or start + duration), the output filename, and whether they want captions and/or vertical reframe.
2. Writes need user approval: cutting and thumbnails create files — confirm the input file, timestamps, and output path first.
3. Run the exact command above, verify the output file exists and has a non-zero size, and report the output path, clip length, and size.

## Safety rules

- Never invent data: if the input file or SRT file does not exist, say so and stop — do not guess paths or timestamps.
- Never claim AI highlight detection — selection is manual.
- Do not overwrite an existing output file without telling the user (the commands use `-y`, so confirm the output path first).
- Handle errors honestly: report ffmpeg's actual error text (last lines) instead of a generic failure.
