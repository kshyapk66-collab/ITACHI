---
name: figma
description: Read Figma files via its REST API — get a file's structure and export nodes as images.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Figma

## What it is

Figma design files, used through the real Figma REST API (`https://api.figma.com/v1`). Read-only: get a file's structure (pages, frames, components) and export nodes as image URLs.

## When to use

- The user asks what's in a Figma file, wants a frame/component exported as an image, or needs a design's structure inspected.
- Do NOT use for editing files, creating designs, or managing projects — this skill is read-only and documents file reading and image export only.

## Setup & auth

- Env var: `FIGMA_ACCESS_TOKEN` — a Personal Access Token.
- Where to get it: in Figma, go to Settings → Personal access tokens → generate a token. The token can only access files the user can already open in Figma.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in any file.

## API reference

Base URL: `https://api.figma.com/v1`
Auth: `X-Figma-Token: <FIGMA_ACCESS_TOKEN>` header.
The file key comes from the file's URL: `https://www.figma.com/design/<file_key>/...` — the part right after `/design/`.

| Action | Method / endpoint | Required params |
|---|---|---|
| `get_file` — a file's structure: name, lastModified, and top-level children (page/frame names) | `GET /files/{file_key}` | `file_key` |
| `export_image` — export node(s) as image URLs | `GET /images/{file_key}` with `ids` (comma-separated node IDs), `format` (default `png`; also `jpg`, `svg`, `pdf`), `scale` (default 1); returns an `images` map of node ID → URL | `file_key`, `node_ids` |

Notes: exported image URLs are temporary — download them promptly if the image is needed later. Node IDs use the `123:456` format shown in the file structure; use the exact IDs, never guess them.

## Workflow

1. Read first: `get_file` to see the file's pages/frames and get exact node IDs, then `export_image` for the nodes wanted.
2. No writes exist in this skill — nothing to approve.
3. Report back with the file name, the frame/node names, and the exported image URLs.

## Safety rules

- Never invent file keys, node IDs, or image URLs — if the API returns nothing, say so.
- Never log, display, or share the access token.
- Only access files the user has authorised. Exported images may contain unreleased design work: don't share them beyond the user.
