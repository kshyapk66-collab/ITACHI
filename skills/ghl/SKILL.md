---
name: ghl
description: Use GoHighLevel (HighLevel) via its API v2 — search, view, and create contacts.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# GoHighLevel (GHL)

## What it is

GoHighLevel (HighLevel) CRM, used through the real HighLevel API v2 (`https://services.leadconnectorhq.com`). Search and view contacts, and create new ones. (The wider HighLevel operation catalog — pipelines, appointments, messages — shares the same base URL and auth; only contacts are documented here.)

## When to use

- The user asks about GoHighLevel / HighLevel contacts: find someone, view a contact, or add a new contact.
- Do NOT use for pipelines, appointments, or messaging unless the exact endpoint is verified first — this skill documents contacts only.

## Setup & auth

- Env var: `GHL_API_KEY` — a Private Integration API key.
- Where to get it: in GoHighLevel, go to Settings → Private Integrations, create an integration with contacts scope, and copy the API key. The key is scoped to one sub-account (location).
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the key in chat, and never put a key value in any file.

## API reference

Base URL: `https://services.leadconnectorhq.com`
Auth headers: `Authorization: Bearer <GHL_API_KEY>`, `Version: 2021-07-28`, `Content-Type: application/json`. The `Version` header is required.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_contacts` — search contacts (id, contactName, email, phone, tags) | `GET /contacts/` with `limit` (default 20, max 100), optional `query` | — |
| `get_contact` — one contact's details | `GET /contacts/{contact_id}` | `contact_id` |
| `create_contact` — create a contact (write, needs user approval) | `POST /contacts/` with JSON body of any of `firstName`, `lastName`, `email`, `phone`; optional `locationId` query param (`location_id`) when creating into a specific location | — (at least a name, email, or phone should be given) |

## Workflow

1. Read first: `list_contacts` (with `query`) to check whether the person already exists before creating a duplicate; `get_contact` for full details.
2. Writes need user approval: show the exact contact fields, get a yes, then `create_contact`.
3. Report back with the contact id, name, and email/phone on file.

## Safety rules

- Never invent contacts, emails, or phone numbers — if the API returns nothing, say so.
- Never log, display, or share the API key. Contact data is personal data: only access what the user asked for, and don't share it beyond the user.
- Creating a contact is a write: always confirm first, and check for an existing contact first to avoid duplicates.
