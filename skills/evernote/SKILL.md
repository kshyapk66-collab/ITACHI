---
name: evernote
description: Read and search Evernote notes and notebooks through the Evernote Cloud API.
version: 0.1.0
---

# Evernote

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Evernote through the Evernote Cloud API (official Python SDK) — list notebooks and search notes.

## When to use

- The user asks to find a note, list notebooks, or search their Evernote.
- Do NOT use for Notion or Google Docs — those have their own skills.

## Setup & auth

- Env var: `EVERNOTE_DEV_TOKEN` (developer token).
- Get it at https://www.evernote.com/api/DeveloperToken.action (sandbox or production). The driver uses production (`sandbox=False`).
- Requires the `evernote3` Python SDK: `pip install evernote3`.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.

## API reference

SDK: `evernote.api.client.EvernoteClient(token=<EVERNOTE_DEV_TOKEN>, sandbox=False)` → `client.get_note_store()`

| Action | SDK call | Params |
|---|---|---|
| `list_notebooks` (read) | `note_store.listNotebooks()` | — |
| `list_notes` (read) | `note_store.findNotes(NoteFilter, offset=0, maxNotes=<limit>)` | `query` (Evernote search grammar, optional), `notebook_guid` (optional), `limit` default 20, max 100 |

- `list_notebooks` returns notebooks with `guid` and `name`.
- `list_notes` uses a `NoteFilter(notebookGuid=..., words=<query>, order=2)` (order 2 = most recently created first). Returns `totalNotes` and notes with `guid`, `title`, `created`.
- Both actions are read-only — creating notes is a separate Evernote API call, not covered here.

## Workflow

1. Read first: list notebooks to get the right `notebook_guid` before searching within one notebook.
2. If a search returns nothing, check the query wording (Evernote search grammar) and whether the right notebook was used — don't guess a GUID.
3. If a required detail is missing, ask the user — never guess it.
4. Report back what was found, in the user's language.

## Safety rules

- Never invent notebook GUIDs, note titles, or content — only use data the user gave or the API returned.
- Never log, repeat, or share the developer token. If the token is invalid/revoked, say so and point the user back to the developer-token page.
- Respect rate limits; do not spam the API.
