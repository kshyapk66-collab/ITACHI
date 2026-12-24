---
name: notion
description: Search, read, and query Notion pages and databases via the Notion API.
version: 0.1.0
---

# Notion

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Notion through the Notion REST API — search pages/databases and query database rows.

## When to use

- The user asks to find a Notion page, search their workspace, or read rows from a Notion database.
- Do NOT use for Evernote or Google Docs — those have their own skills.

## Setup & auth

- Env var: `NOTION_TOKEN` (Internal Integration Secret, starts with `ntn_` or `secret_`).
- Get it at https://www.notion.so/my-account/integrations → New integration → copy the secret. Then share each page/database the integration needs with it (page → `···` → Add connections → pick the integration). Pages NOT shared with the integration are invisible to the API.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Auth headers on every call: `Authorization: Bearer <NOTION_TOKEN>`, `Notion-Version: 2022-06-28`, `Content-Type: application/json`.

## API reference

Base URL: `https://api.notion.com/v1`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `search` (read) | POST | `/search` | `query` |
| `query_database` (read) | POST | `/databases/{database_id}/query` | `database_id` (32-char database ID) |

- `search` body: `{"query": "<text>", "page_size": 10}`. Returns results with `id`, `object` (`page`/`database`), and title.
- `query_database` body: `{"page_size": 10}`. Returns rows with `id` and title. Both actions are read-only — creating/updating pages is a separate Notion API call, not covered here.

## Workflow

1. Read first: search to find the page/database ID before querying anything.
2. If search returns nothing, the page probably isn't shared with the integration — tell the user to share it, don't guess an ID.
3. If a required detail (e.g. search text or database ID) is missing, ask the user — never guess it.
4. Report back what was found, in the user's language.

## Safety rules

- Never invent page IDs, database IDs, or content — only use data the user gave or the API returned.
- Never log, repeat, or share the integration token. If the token is invalid or a page isn't shared, say so plainly.
- Respect rate limits; do not spam the API.
