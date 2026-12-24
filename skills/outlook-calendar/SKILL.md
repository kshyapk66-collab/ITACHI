---
name: outlook-calendar
description: View, create, and delete events in the user's Outlook Calendar via Microsoft Graph.
version: 0.1.0
---

# Outlook Calendar

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Manages the user's Outlook Calendar — list upcoming events, create events, and delete events — via the Microsoft Graph API.

## When to use

- The user asks about their Outlook calendar: what's on, create an event, or delete an event.
- Do NOT use for mail or contacts — see the `outlook-mail` and `outlook-contacts` skills. Do NOT use for Google Calendar.

## Setup & auth (shared Microsoft Graph setup)

All three Outlook skills (`outlook-calendar`, `outlook-contacts`, `outlook-mail`) share one token — see the `outlook-mail` skill for the full shared setup. In short:

- Env var: `MICROSOFT_ACCESS_TOKEN` (shared across all three Outlook skills).
- Where the user gets it: register an app at https://portal.azure.com (Microsoft Entra) with the delegated scopes below, complete OAuth2, and use the resulting access token. For quick testing, mint a token in Graph Explorer at https://developer.microsoft.com/graph/graph-explorer.
- Scopes for this skill: `Calendars.Read` (list) and `Calendars.ReadWrite` (create/delete).
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, never put a token value in this file or in any message.
- Auth: `Authorization: Bearer <MICROSOFT_ACCESS_TOKEN>` + `Content-Type: application/json` on every call.

## API reference

Base URL: `https://graph.microsoft.com/v1.0/me/calendar`

| Action | Endpoint | Params |
|---|---|---|
| `list_events` | `GET /events` (query: `$top`, `$orderby=start/dateTime`, optional `$filter=start/dateTime ge '<start>'`) | `start` (string — ISO8601 lower bound), `limit` (integer, default 20, max 100) |
| `create_event` | `POST /events` with JSON `{"subject", "start": {"dateTime", "timeZone"}, "end": {"dateTime", "timeZone"}, "body": {"contentType": "Text", "content"}}` | `subject`, `start`, `end` (all required, ISO8601 date-times), `timezone` (default `"UTC"`), `body` (optional text) |
| `delete_event` | `DELETE /events/{event_id}` | `event_id` (string, required) |

Events return `id`, `subject`, `start.dateTime`, `end.dateTime`, and `location.displayName`.

## Workflow

1. If not connected, explain the user needs to connect their Microsoft account via the secure setup flow (shared token — connecting once covers all three Outlook skills).
2. Read first: call `list_events` to see what's on the calendar before creating or deleting anything.
3. Writes need user approval: confirm the event details before `create_event`, and confirm explicitly before `delete_event` (deletion is irreversible).

## Safety rules

- Never invent events, times, or event IDs — read them from `list_events` first.
- Never create or delete events without the user's explicit confirmation of the details.
- Never log or share credentials. Never put the access token in a file, message, or URL.
