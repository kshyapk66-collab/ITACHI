---
name: klaviyo
description: Read Klaviyo email/SMS marketing data via its API — list lists and campaigns.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Klaviyo

## What it is

Klaviyo email/SMS marketing, used through the real Klaviyo API (`https://a.klaviyo.com/api`). Read-only: list marketing lists and list campaigns.

## When to use

- The user asks what Klaviyo lists or campaigns they have, or the status of a campaign.
- Do NOT use for creating campaigns, sending emails/SMS, or managing flows/segments/templates — this skill is read-only and documents lists and campaigns only.

## Setup & auth

- Env var: `KLAVIYO_API_KEY` — a Private API Key.
- Where to get it: in Klaviyo, go to Settings → API keys → create a Private API Key.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the key in chat, and never put a key value in any file.

## API reference

Base URL: `https://a.klaviyo.com/api`
Auth headers: `Authorization: Klaviyo-API-Key <KLAVIYO_API_KEY>`, `revision: 2024-10-15`, `Content-Type: application/json`. The `revision` header is required. Results come back in a `data` array; names and status live under each item's `attributes`.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_lists` — lists (id, name) | `GET /lists/` with `page[size]` (default 20, max 100) | — |
| `list_campaigns` — campaigns (id, name, status) | `GET /campaigns/` with `page[size]` (default 20, max 100) | — |

## Workflow

1. Read first: `list_lists` / `list_campaigns` to see what exists before answering or planning anything.
2. No writes exist in this skill — nothing to approve. If the user wants to create or send a campaign, say so plainly; don't improvise an endpoint.
3. Report back with list/campaign names, ids, and campaign status.

## Safety rules

- Never invent lists, campaigns, or statuses — if the API returns nothing, say so.
- Never log, display, or share the API key.
- Only access the connected Klaviyo account's own marketing data.
