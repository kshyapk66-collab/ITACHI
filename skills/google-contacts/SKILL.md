---
name: google-contacts
description: Search, view, and create the user's Google Contacts via the People API.
version: 0.1.0
---

# Google Contacts

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Google Contacts through the Google People API — list the user's contacts (names + email addresses) and create new contacts.

## When to use

- The user asks to find, look up, list, or add a contact (name, phone-book entry, email address).
- Do NOT use for Gmail, Calendar, or Drive — those have their own skills.

## Setup & auth

- Env var: `GOOGLE_OAUTH_TOKEN` (OAuth2 access token, shared with the other Google skills).
- Get it via the Google OAuth Playground (https://developers.google.com/oauthplayground): select the People API scopes (`contacts` / `contacts.readonly`), authorize, and copy the access token.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Required scopes: `https://www.googleapis.com/auth/contacts.readonly` (reads), `https://www.googleapis.com/auth/contacts` (writes).
- Auth header on every call: `Authorization: Bearer <GOOGLE_OAUTH_TOKEN>`, `Content-Type: application/json`.

## API reference

Base URL: `https://people.googleapis.com/v1`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `list_contacts` (read) | GET | `/people/me/connections?personFields=names,emailAddresses&pageSize=<limit>` | — (`limit` default 50, max 200) |
| `create_contact` (write) | POST | `/people:createContact` | `given_name`, `family_name` (optional: `email`) |

- `list_contacts` returns `connections[]` with `resourceName`, `names[].displayName`, `emailAddresses[].value`.
- `create_contact` body: `{"names": [{"givenName": ..., "familyName": ...}], "emailAddresses": [{"value": ...}]}` (email only if given).

## Workflow

1. Read first: list contacts to check whether the person already exists before creating a duplicate.
2. Writes need user approval: state the exact name/email you will add and get a yes before calling `create_contact`.
3. If a required detail (e.g. email) is missing, ask the user — never guess it.
4. Report back what was found or created (name + email), in the user's language.

## Safety rules

- Never invent a contact, email address, or phone number — only use data the user gave or the API returned.
- Never log, repeat, or share the OAuth token. If the token is expired/revoked, say so and point the user back to the OAuth Playground flow.
- Respect rate limits; do not spam the API.
