---
name: dropbox
description: Browse Dropbox files and folders and read file metadata via the Dropbox API v2.
version: 0.1.0
---

# Dropbox

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Dropbox is a cloud file-storage service. This skill reads Dropbox through the Dropbox API v2: list files and folders at a path, and get metadata for one file or folder.

## When to use

- The user asks what's in a Dropbox folder, wants to find a file, or needs size/modified details for a specific Dropbox path.
- Do NOT use for upload, download, share links, or space-usage checks — those are not implemented in this skill; say so plainly if asked instead of inventing endpoints.

## Setup & auth

- Env var: `DROPBOX_ACCESS_TOKEN`.
- Get it by creating an app at https://www.dropbox.com/developers/apps, enabling the `files.metadata.read` scope, and generating an access token on the app page (for personal use).
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in this file.

## API reference

Base URL: `https://api.dropboxapi.com/2`

Headers on every call:

```
Authorization: Bearer <DROPBOX_ACCESS_TOKEN>
Content-Type: application/json
```

Unlike most REST APIs, Dropbox v2 metadata calls are `POST` with a JSON body.

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `list_folder` (read) | `POST /2/files/list_folder` with `{"path": "<path>", "recursive": false, "limit": 100}` | none (`path` default `""` = root; `recursive` default false; `limit` default 100, max 2000) | Returns entries with `name`, `path_lower`, `.tag` (file/folder), `size`, `client_modified`, plus `has_more` (use `/files/list_folder/continue` with the cursor if true — not implemented here, so report that more entries exist). |
| `get_metadata` (read) | `POST /2/files/get_metadata` with `{"path": "<path>"}` | `path` (full Dropbox path, e.g. `/docs/report.pdf`) | Metadata for one file or folder. |

## Workflow

1. Read first: both actions are reads — run them directly, no approval needed.
2. Start at the root (`path: ""`) and drill into folders by path; use `get_metadata` for details on one item.
3. Report names, paths, sizes, and dates exactly as returned.

## Safety rules

- Never invent data: if an API returns no entries, say so. Do not fabricate file listings.
- Never log, display, or share `DROPBOX_ACCESS_TOKEN`.
- Only access the Dropbox account the token belongs to. Handle errors honestly with the actual error.
