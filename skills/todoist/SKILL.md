---
name: todoist
description: Read and manage Todoist tasks, projects, comments, labels, filters, and reminders.
version: 0.1.0
---

# Todoist

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Todoist through the Todoist REST API v1 — list tasks and create tasks.

## When to use

- The user asks to see their Todoist tasks or add a task to Todoist.
- Do NOT use for Google Tasks, Asana, or Linear — those have their own skills.

## Setup & auth

- Env var: `TODOIST_API_TOKEN`.
- Get it in Todoist: Settings → Integrations → Developer tab → copy the API token.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Auth header on every call: `Authorization: Bearer <TODOIST_API_TOKEN>`, `Content-Type: application/json`.

## API reference

Base URL: `https://api.todoist.com/api/v1`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `list_tasks` (read) | GET | `/tasks?limit=20` | — |
| `create_task` (write) | POST | `/tasks` | `content` |

- `list_tasks` returns tasks with `id`, `content`, and `due.date`.
- `create_task` body: `{"content": "<task text>"}`. Returns the new task's `id` and `content`.

## Workflow

1. Read first: list existing tasks before creating one, to avoid duplicates.
2. Writes need user approval: state the exact task text and get a yes before calling `create_task`.
3. If a required detail (e.g. the task text) is missing, ask the user — never guess it.
4. Report back what was listed or created, in the user's language.

## Safety rules

- Never invent task IDs, contents, or due dates — only use data the user gave or the API returned.
- Never log, repeat, or share the API token. If the token is invalid/revoked, say so and point the user back to Todoist Settings → Integrations → Developer.
- Respect rate limits; do not spam the API.
