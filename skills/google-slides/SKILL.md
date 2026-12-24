---
name: google-slides
description: Read, create, and edit the user's Google Slides presentations.
version: 0.1.0
---

# Google Slides

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Google Slides through the Slides API v1 — read a presentation's metadata and slide list, and create blank presentations.

## When to use

- The user asks to create a slide deck, or to check a presentation's title and how many slides it has.
- Do NOT use for Sheets, Docs, or Forms — those have their own skills.

## Setup & auth

- Env var: `GOOGLE_OAUTH_TOKEN` (OAuth2 access token, shared with the other Google skills).
- Get it via the Google OAuth Playground (https://developers.google.com/oauthplayground): select the Google Slides API scope (`presentations`), authorize, and copy the access token.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Required scopes: `https://www.googleapis.com/auth/presentations.readonly` (reads), `https://www.googleapis.com/auth/presentations` (writes).
- Auth header on every call: `Authorization: Bearer <GOOGLE_OAUTH_TOKEN>`, `Content-Type: application/json`.

## API reference

Base URL: `https://slides.googleapis.com/v1/presentations`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `get_presentation` (read) | GET | `/{presentation_id}` | `presentation_id` (from the deck's URL) |
| `create_presentation` (write) | POST | `/` | `title` |

- `get_presentation` returns `title`, `slide_count`, and `slides[]` with each slide's `objectId` (up to 50 shown).
- `create_presentation` body: `{"title": "<title>"}`. Returns `presentationId` and `title`. Note: this creates a blank deck only — adding slides/content is a separate Slides API `batchUpdate` call, not covered here.

## Workflow

1. Read first: to inspect a deck, you need its presentation ID from its URL.
2. Writes need user approval: state the exact presentation title you will create and get a yes before calling `create_presentation`.
3. If a required detail (e.g. title or presentation ID) is missing, ask the user — never guess it.
4. Report back the title and slide count when reading, or the new presentation ID when creating.

## Safety rules

- Never invent presentation IDs, titles, or slide contents — only use data the user gave or the API returned.
- Never log, repeat, or share the OAuth token. If the token is expired/revoked, say so and point the user back to the OAuth Playground flow.
- Respect rate limits; do not spam the API.
