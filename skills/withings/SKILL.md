---
name: withings
description: Read Withings body measurements — weight, body fat, heart rate, SpO2, and temperature.
version: 0.1.0
---

# Withings

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Reads the user's body measurements from Withings (scale, watch, and other devices) — weight, body fat mass, heart rate, SpO2, and body temperature — via the Withings Web API.

## When to use

- The user asks about their weight, body fat, heart rate, SpO2, temperature, or recent measurement history from Withings.
- Do NOT use for activity, sleep, or workout data — this skill only covers body measurements (`getmeas`).

## Setup & auth

- Env var: `WITHINGS_ACCESS_TOKEN`
- Where the user gets it: create an app at https://developer.withings.com and complete OAuth2 with the `user.metrics` scope; the resulting access token is `WITHINGS_ACCESS_TOKEN`.
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, never put a token value in this file or in any message.
- Auth: `Authorization: Bearer <WITHINGS_ACCESS_TOKEN>` on every call.

## API reference

Base URL: `https://wbsapi.withings.net`

| Action | Endpoint | Params |
|---|---|---|
| `get_body_measures` | `GET /measure` (query: `action=getmeas`, `meastypes`, `category=1`, `lastupdate`) | `meastypes` (string, default `"1,76,11"` — comma-separated measure type IDs), `since` (integer, default 0 — Unix timestamp lower bound, sent as `lastupdate`), `limit` (integer, default 20) |

Measure type IDs: `1` = weight (kg), `76` = body fat mass (kg), `11` = heart rate (bpm), `54` = SpO2 (%), `71` = body temperature (°C). Values are scaled by their `unit` exponent (`value × 10^unit`). Returns measurement groups with `date` and the decoded measures.

## Workflow

1. If not connected, explain the user needs a Withings app + OAuth2 token (`user.metrics` scope) via the secure setup flow.
2. Read first: call `get_body_measures` with the measure types the user asked about (default weight + fat mass + heart rate).
3. Reads only — no writes exist in this skill.

## Safety rules

- Health data is sensitive: report only what the user asked for, to the user only. Never share, log, or forward measurements to anyone else.
- Never invent measurements — report exactly what the API returned, with the correct units.
- Never log or share credentials. Never put the access token in a file, message, or URL.
