---
name: outlook-contacts
description: List, search, and create contacts in the user's Outlook account via Microsoft Graph.
version: 0.1.0
---

# Outlook Contacts

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Manages the user's Outlook contacts — list/search contacts and create new ones — via the Microsoft Graph API.

## When to use

- The user asks to find someone in their Outlook contacts or add a new contact.
- Do NOT use for mail or calendar — see the `outlook-mail` and `outlook-calendar` skills.

## Setup & auth (shared Microsoft Graph setup)

All three Outlook skills (`outlook-calendar`, `outlook-contacts`, `outlook-mail`) share one token — see the `outlook-mail` skill for the full shared setup. In short:

- Env var: `MICROSOFT_ACCESS_TOKEN` (shared across all three Outlook skills).
- Where the user gets it: register an app at https://portal.azure.com (Microsoft Entra) with the delegated scopes below, complete OAuth2, and use the resulting access token. For quick testing, mint a token in Graph Explorer at https://developer.microsoft.com/graph/graph-explorer.
- Scopes for this skill: `Contacts.Read` (list/search) and `Contacts.ReadWrite` (create).
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, never put a token value in this file or in any message.
- Auth: `Authorization: Bearer <MICROSOFT_ACCESS_TOKEN>` + `Content-Type: application/json` on every call.

## API reference

Base URL: `https://graph.microsoft.com/v1.0/me/contacts`

| Action | Endpoint | Params |
|---|---|---|
| `list_contacts` | `GET /contacts` (query: `$top`, optional `$search="<query>"`) | `query` (string — search keywords), `limit` (integer, default 20, max 100) |
| `create_contact` | `POST /contacts` with JSON `{"givenName", "surname", "displayName", "emailAddresses": [{"address": ...}]}` | `given_name`, `surname`, `display_name`, `email` (all optional in the driver, but give at least a name or an email) |

Contacts return `id`, `displayName`, and `emails` (list of addresses).

## Workflow

1. If not connected, explain the user needs to connect their Microsoft account via the secure setup flow (shared token — connecting once covers all three Outlook skills).
2. Read first: call `list_contacts` (with `query` when searching) before creating a duplicate — check whether the person already exists.
3. Writes need user approval: confirm the contact details before `create_contact`.

## Safety rules

- Never invent contact details or email addresses — report only what the API returned, and only create contacts with details the user supplied.
- Never log or share credentials. Never put the access token in a file, message, or URL.
