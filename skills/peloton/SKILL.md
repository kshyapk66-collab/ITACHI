---
name: peloton
description: List recent Peloton workouts with ride, discipline, and output details.
version: 0.1.0
---

# Peloton

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Reads the user's Peloton workout history — recent rides/classes with title, fitness discipline, start time, and total output.

**Important: these are unofficial endpoints** — the same endpoints Peloton's own apps use (`api.onepeloton.com`). They are not a documented public API and may change without notice. If a call fails, check whether the endpoint changed before assuming a credential problem.

## When to use

- The user asks about their recent Peloton workouts, ride history, or training output.
- Do NOT use for browsing classes, schedules, or booking workouts — this skill only lists completed workouts.

## Setup & auth

- Env vars: `PELOTON_USERNAME` (Peloton account email) and `PELOTON_PASSWORD`.
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the username/password in chat, never put credential values in this file or in any message.
- Auth flow: `POST https://api.onepeloton.com/auth/login` with JSON `{"username_or_email": ..., "password": ...}`. The response returns `session_id` and `user_id`. Subsequent calls send `Cookie: peloton_session_id=<session_id>`.

## API reference

Base URL: `https://api.onepeloton.com`

| Action | Endpoint | Params |
|---|---|---|
| `list_workouts` | `GET /api/user/{user_id}/workouts` (query: `page=0`, `limit`, `joins=ride`) | `limit` (integer, default 10, max 50) |

Returns each workout with `id`, ride `title`, `fitness_discipline`, `start_time`, and `total_output` (from `summary.total_output`).

## Workflow

1. If not connected, explain the user needs to connect their Peloton account via the secure setup flow.
2. Log in to get `session_id` + `user_id`, then list workouts (read-only — no writes exist in this skill).
3. Report the workouts found; never invent workout data.

## Safety rules

- Never invent workout data, dates, or output numbers — report only what the API returned.
- Never log or share credentials. Never put the username/password in a file, message, or URL.
- Because the endpoints are unofficial, expect breakage on Peloton's side; report failures plainly instead of guessing results.
