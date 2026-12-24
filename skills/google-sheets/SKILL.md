---
name: google-sheets
description: Read and write the user's Google Sheets via the Sheets API v4.
version: 0.1.0
---

# Google Sheets

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Google Sheets through the Sheets API v4 — read cell ranges and append rows.

## When to use

- The user asks to read a spreadsheet, check values in a sheet, or add a row of data to one.
- Do NOT use for Docs, Slides, or Forms — those have their own skills.

## Setup & auth

- Env var: `GOOGLE_OAUTH_TOKEN` (OAuth2 access token, shared with the other Google skills).
- Get it via the Google OAuth Playground (https://developers.google.com/oauthplayground): select the Google Sheets API scopes (`spreadsheets`), authorize, and copy the access token.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Required scopes: `https://www.googleapis.com/auth/spreadsheets.readonly` (reads), `https://www.googleapis.com/auth/spreadsheets` (writes).
- Auth header on every call: `Authorization: Bearer <GOOGLE_OAUTH_TOKEN>`, `Content-Type: application/json`.

## API reference

Base URL: `https://sheets.googleapis.com/v4/spreadsheets`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `read_range` (read) | GET | `/{spreadsheet_id}/values/{range}` | `spreadsheet_id` (from the sheet's URL), `range` (A1 notation, e.g. `Sheet1!A1:D20`) |
| `append_row` (write) | POST | `/{spreadsheet_id}/values/{range}:append?valueInputOption=USER_ENTERED` | `spreadsheet_id`, `range`, `values` (array of strings, left to right) |

- `read_range` returns `range` and `values` (2D array of rows).
- `append_row` body: `{"values": [[...row values...]]}`. Returns `updates.updatedRange` and `updates.updatedRows`.

## Workflow

1. Read first: read the target range before appending, so the new row matches the sheet's existing columns.
2. Writes need user approval: state the exact spreadsheet, range, and row values and get a yes before calling `append_row`.
3. If a required detail (e.g. spreadsheet ID or range) is missing, ask the user — never guess it.
4. Report back what was read or appended, in the user's language.

## Safety rules

- Never invent spreadsheet IDs, ranges, or cell values — only use data the user gave or the API returned.
- Never log, repeat, or share the OAuth token. If the token is expired/revoked, say so and point the user back to the OAuth Playground flow.
- Respect rate limits; do not spam the API.
