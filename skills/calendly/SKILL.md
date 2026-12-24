---
name: calendly
description: Read Calendly scheduling data via its API v2 — list event types and scheduled events.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Calendly

## What it is

Calendly scheduling, used through the real Calendly API v2 (`https://api.calendly.com`). Read-only: list the user's event types and list scheduled events.

## When to use

- The user asks what Calendly event types they have, what's booked, or who's coming up on their Calendly schedule.
- Do NOT use for creating, cancelling, or rescheduling bookings — this skill is read-only.

## Setup & auth

- Env var: `CALENDLY_API_TOKEN` — a Personal Access Token.
- Where to get it: https://calendly.com/integrations/api_webhooks → create a Personal Access Token.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in any file.

## API reference

Base URL: `https://api.calendly.com`
Auth: `Authorization: Bearer <CALENDLY_API_TOKEN>`, `Content-Type: application/json`.
Both list calls first resolve the current user via `GET /users/me` and pass that user's URI as the `user` query param. Results come back in a `collection` array.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_event_types` — event types (uri, name, slug, scheduling_url, active) | `GET /event_types` with `user=<me uri>`, `count` (default 20, max 100) | — |
| `list_events` — scheduled events (uri, name, start_time, end_time, status), sorted by start time ascending | `GET /scheduled_events` with `user=<me uri>`, `count` (default 20, max 100), `sort=start_time:asc`, optional `min_start_time` (ISO-8601 lower bound) | — |

## Workflow

1. Read first: `list_event_types` to see what's bookable, `list_events` (with `min_start_time` set to now) to see what's coming up.
2. No writes exist in this skill — nothing to approve. If the user wants to cancel or reschedule, say so plainly; don't improvise an endpoint.
3. Report back with event names, times, and status; include the scheduling URL for event types when relevant.

## Safety rules

- Never invent events, times, or invitees — if the API returns nothing, say so.
- Never log, display, or share the API token.
- Only access the connected user's own Calendly data.
