---
name: vercel
description: List Vercel projects and recent deployments via the Vercel REST API.
version: 0.1.0
---

# Vercel

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Vercel is a hosting/deployment platform for web apps. This skill reads Vercel through its REST API: list projects and list recent deployments with their state and URL.

## When to use

- The user asks what projects they have on Vercel, or what their recent deployments look like (which are live, failed, building, and their URLs).
- Do NOT use for promoting deployments, managing domains, or editing environment variables — those are not implemented in this skill; say so plainly if asked instead of inventing endpoints.

## Setup & auth

- Env var: `VERCEL_TOKEN`.
- Get it in the Vercel dashboard under **Settings → Tokens → Create Token**.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in this file.

## API reference

Base URL: `https://api.vercel.com`

Headers on every call:

```
Authorization: Bearer <VERCEL_TOKEN>
```

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `list_projects` (read) | `GET /v9/projects` | none | Returns projects with `id`, `name`, `framework`. |
| `list_deployments` (read) | `GET /v6/deployments?limit=10` | none | Returns the 10 most recent deployments with `id` (`uid`), `name`, `state`, and `url`. |

## Workflow

1. Read first: both actions are reads — run them directly, no approval needed.
2. To answer "is my site live?", list deployments and report the latest one's `state` and `url` as returned.
3. If the user wants a new deploy or a promotion to production, that is outside this skill — say so and ask how they want to proceed.

## Safety rules

- Never invent data: if an API returns no projects or deployments, say so. Do not fabricate deploy states or URLs.
- Never log, display, or share `VERCEL_TOKEN`.
- Only access the account/team the token belongs to. Handle errors honestly with the actual error.
