---
name: google-forms
description: Read, create, and update the user's Google Forms, and read form responses.
version: 0.1.0
---

# Google Forms

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Google Forms through the Google Forms API v1 — create empty forms and read their responses.

## When to use

- The user asks to create a form/survey/quiz, or to check who answered a form and what they said.
- Do NOT use for Sheets or Docs — those have their own skills.

## Setup & auth

- Env var: `GOOGLE_OAUTH_TOKEN` (OAuth2 access token, shared with the other Google skills).
- Get it via the Google OAuth Playground (https://developers.google.com/oauthplayground): select the Google Forms API scopes (`forms.body`, `forms.responses.readonly`), authorize, and copy the access token.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Required scopes: `https://www.googleapis.com/auth/forms.body` (create), `https://www.googleapis.com/auth/forms.body.readonly` (read responses).
- Auth header on every call: `Authorization: Bearer <GOOGLE_OAUTH_TOKEN>`, `Content-Type: application/json`.

## API reference

Base URL: `https://forms.googleapis.com/v1/forms`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `create_form` (write) | POST | `/` | `title` |
| `get_responses` (read) | GET | `/{form_id}/responses` | `form_id` |

- `create_form` body: `{"info": {"title": "<title>"}}`. Returns `formId` and `responderUri` (the link to share with respondents).
- `get_responses` returns `responses[]` with `responseId` and `answers` (up to 50 shown). Note: this skill creates the empty form only — adding questions/items is a separate Forms API `batchUpdate` call, not covered here.

## Workflow

1. Read first: to check responses, you need the form's ID (from its URL or from `create_form` output).
2. Writes need user approval: state the exact form title you will create and get a yes before calling `create_form`.
3. If a required detail (e.g. form title or form ID) is missing, ask the user — never guess it.
4. Report back the form link (`responderUri`) on creation, or a summary/count of responses when reading.

## Safety rules

- Never invent form titles, IDs, or responses — only use data the user gave or the API returned.
- Never log, repeat, or share the OAuth token. If the token is expired/revoked, say so and point the user back to the OAuth Playground flow.
- Respect rate limits; do not spam the API.
