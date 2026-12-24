---
name: zoom
description: Manage Zoom via its API with Server-to-Server OAuth — list upcoming meetings and schedule new ones.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Zoom

## What it is

Zoom meetings, used through the real Zoom API (`https://api.zoom.us/v2`) with Server-to-Server OAuth. List upcoming meetings and schedule new ones (with join URL).

## When to use

- The user asks to see their upcoming Zoom meetings or schedule a Zoom meeting.
- Do NOT use for joining a meeting, recordings, or webinar admin — this skill covers listing and creating meetings only.

## Setup & auth

- Env vars: `ZOOM_CLIENT_ID`, `ZOOM_CLIENT_SECRET`, `ZOOM_ACCOUNT_ID`.
- Where to get them: Zoom Marketplace (marketplace.zoom.us) → Develop → Build App → Server-to-Server OAuth → add the `meeting:read` and `meeting:write` scopes → copy the Client ID, Client Secret, and Account ID.
- Auth flow: POST `https://zoom.us/oauth/token` with `grant_type=account_credentials&account_id=<ACCOUNT_ID>` and a `Basic base64(client_id:client_secret)` header; the returned `access_token` (valid ~1 hour) is then used as `Authorization: Bearer <token>` on API calls. Cache and reuse the token until near expiry.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the client secret in chat, and never put credential values in any file.

## API reference

Base URL: `https://api.zoom.us/v2`
Auth: `Authorization: Bearer <access_token>`, `Content-Type: application/json`.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_meetings` — list upcoming meetings (id, topic, start_time, join_url) | `GET /users/me/meetings` with `type=upcoming`, `page_size=10` | — |
| `create_meeting` — schedule a meeting (write, needs user approval); returns id, topic, join_url, start_time | `POST /users/me/meetings` with JSON `{"topic", "type": 2, "start_time", "duration"}` | `topic`; optional `start_time` (ISO-8601, e.g. `2026-10-02T10:00:00`), `duration_min` (default 60) |

## Workflow

1. Read first: `list_meetings` to check what's already scheduled before creating anything.
2. Writes need user approval: show the exact topic, start time, and duration, get a yes, then `create_meeting`.
3. Report back with the meeting topic, start time, and join URL.

## Safety rules

- Never invent meeting IDs, times, or join URLs — if the API returns nothing, say so.
- Never log, display, or share the client secret, account ID, or access token.
- Creating a meeting is a write: always confirm first. If no `start_time` is given, confirm that too — don't assume one.
