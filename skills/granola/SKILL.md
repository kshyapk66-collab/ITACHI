---
name: granola
description: Search and read Granola meeting notes and transcripts via Granola's public API.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Granola

## What it is

Granola meeting notes, used through Granola's official public API (`https://public-api.granola.ai/v1`, docs at https://docs.granola.ai). List meeting notes, search them by title, and read a note's AI summary and full transcript. Read-only.

## When to use

- The user asks about a past meeting: what was discussed, what the notes/transcript say, or finding a meeting note by topic.
- Do NOT use for recording meetings, editing notes, or creating action items — this skill is read-only.

## Setup & auth

- Env var: `GRANOLA_API_KEY` — an API key starting with `grn_...`.
- Where to get it: in Granola, create an API key. API access requires a Granola plan that includes it.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the key in chat, and never put a key value in any file.

## API reference

Base URL: `https://public-api.granola.ai/v1`
Auth: `Authorization: Bearer <GRANOLA_API_KEY>`.
Notes have `id`, `title`, `owner` (name/email), `created_at`, `updated_at`, and a web URL at `https://notes.granola.ai/d/<id>`.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_notes` — list notes (newest pages; supports filters and pagination) | `GET /notes` with optional `created_after`, `created_before`, `updated_after` (all `YYYY-MM-DD`), `folder_id`, `cursor`, `page_size` (default 10, min 1, max 30); response has `notes`, `hasMore`, `cursor` | — |
| `get_note` — read one note with its AI summary and (optionally) full transcript | `GET /notes/{note_id}` with `include=transcript` when `include_transcript` is true (default true); response also passes through `summary`, `transcript`, `notes`, `action_items` when present | `note_id` |
| `search_notes` — search notes by title substring | Client-side filter, not a server endpoint: pages through `GET /notes` (`page_size=30`, up to 5 pages) and matches the query against note titles; limit default 10, max 30 | `query` |

Note on search: the Granola API has no server-side search endpoint, so `search_notes` only finds matches among recent notes (up to ~150 scanned). If it finds nothing, say the title search came up empty — don't claim the topic was never discussed.

## Workflow

1. Read first: `list_notes` (with a date filter if the user remembers when the meeting was) or `search_notes` for a title match, then `get_note` for the full summary/transcript.
2. No writes exist in this skill — nothing to approve.
3. Report back with the note title, date, owner, and a link to the note (`https://notes.granola.ai/d/<id>`), plus the summary or the relevant transcript passage — quote it, don't paraphrase away the details.

## Safety rules

- Never invent meeting content, attendees, or action items — if the API returns nothing, say so.
- Never log, display, or share the API key. Meeting notes and transcripts are private: only access what the user asked for, and don't share their content beyond the user.
- Transcripts can be long — quote the relevant part, not the whole transcript, unless the user asks for all of it.
