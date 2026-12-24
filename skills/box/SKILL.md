---
name: box
description: Search and browse Box files and folders via the Box API v2.
version: 0.1.0
---

# Box

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Box is a cloud content-management and file-storage platform. This skill reads Box through the Box API v2: list folder contents, search content, and get metadata for one file.

## When to use

- The user asks what's in a Box folder, wants to find a file by name, or needs details (size, modified date) for a specific Box file.
- Do NOT use for upload, download, move, rename, delete, restore, or sharing — those are not implemented in this skill; say so plainly if asked instead of inventing endpoints.

## Setup & auth

- Env var: `BOX_ACCESS_TOKEN`.
- Get a developer token at https://app.box.com/developers/console — create an app and generate a developer token (short-lived, for testing). For long-term use, implement OAuth2 instead of a developer token.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in this file.
- Developer tokens expire quickly — if a call returns 401, the token needs regenerating; do not ask the user to paste a new one in chat.

## API reference

Base URL: `https://api.box.com/2.0`

Headers on every call:

```
Authorization: Bearer <BOX_ACCESS_TOKEN>
```

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `list_folder` (read) | `GET /2.0/folders/{folder_id}/items?limit=<n>` | none (`folder_id` default `0` = root; `limit` default 50, max 200) | Returns entries with `id`, `name`, `type` (file/folder), `size`, `modified_at`. |
| `search` (read) | `GET /2.0/search?query=<q>&limit=<n>` | `query` (`limit` default 20, max 200) | Search Box content by query string. |
| `get_file_info` (read) | `GET /2.0/files/{file_id}` | `file_id` | Metadata for one file: `id`, `name`, `type`, `size`, `modified_at`. |

## Workflow

1. Read first: all three actions are reads — run them directly, no approval needed.
2. Start from `list_folder` (root is folder `0`) or `search` to find a file ID, then `get_file_info` for details.
3. Report file/folder IDs, names, sizes, and dates exactly as returned.

## Safety rules

- Never invent data: if an API returns no entries, say so. Do not fabricate file listings.
- Never log, display, or share `BOX_ACCESS_TOKEN`.
- Only access the Box account the token belongs to. Handle errors honestly with the actual error.
