---
name: tessie
description: Monitor a Tesla vehicle via Tessie — list vehicles and read live state (battery, location, locks).
version: 0.1.0
---

# Tessie

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Reads a Tesla vehicle's live state through the Tessie API — battery level/range, charging state, odometer, lock status, and GPS location — and lists the vehicles on the account.

## When to use

- The user asks about their Tesla: battery, range, charging, where the car is, whether it's locked, or which vehicles are on their Tessie account.
- Do NOT use to send commands to the car (lock/unlock, start charging, etc.) — this skill is read-only.

## Setup & auth

- Env vars: `TESSIE_API_TOKEN` (required), `TESSIE_VIN` (optional — default vehicle).
- Where the user gets the token: sign up at https://dash.tessie.com and generate an API token there.
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, never put a token value in this file or in any message.
- Auth: `Authorization: Bearer <TESSIE_API_TOKEN>` on every call.

## API reference

Base URL: `https://api.tessie.com`

| Action | Endpoint | Params |
|---|---|---|
| `list_vehicles` | `GET /vehicles` | — |
| `get_state` | `GET /{vin}/state` (query: `fields=all`) | `vin` (string — falls back to `TESSIE_VIN` if not passed; one of the two is required) |

`get_state` returns `battery_level`, `battery_range`, `charging_state`, `odometer`, `locked`, `latitude`, `longitude`. `list_vehicles` returns each vehicle's `vin` and `display_name`.

## Workflow

1. If not connected, explain the user needs a Tessie token from dash.tessie.com via the secure setup flow.
2. If the user has more than one vehicle, call `list_vehicles` first and confirm which VIN to read — never guess a VIN.
3. Reads only — no writes exist in this skill.

## Safety rules

- Vehicle location is sensitive: report it only to the user, only when they asked for it. Never share or log location data elsewhere.
- Never invent battery, location, or lock data — report only what the API returned.
- Never log or share credentials. Never put the API token in a file, message, or URL.
