---
name: google-tasks
description: Manage the user's Google Tasks — lists, task details, creation, updates, and completion.
version: 0.1.0
---

# Google Tasks

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Google Tasks through the Tasks API v1 — list task lists, list/create/complete tasks.

## When to use

- The user asks to see their to-do lists, add a task, or mark a task done in Google Tasks.
- Do NOT use for Todoist, Asana, or Linear — those have their own skills.

## Setup & auth

- Env var: `GOOGLE_OAUTH_TOKEN` (OAuth2 access token, shared with the other Google skills).
- Get it via the Google OAuth Playground (https://developers.google.com/oauthplayground): select the Google Tasks API scope (`tasks`), authorize, and copy the access token.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Required scopes: `https://www.googleapis.com/auth/tasks.readonly` (reads), `https://www.googleapis.com/auth/tasks` (writes).
- Auth header on every call: `Authorization: Bearer <GOOGLE_OAUTH_TOKEN>`, `Content-Type: application/json`.

## API reference

Base URL: `https://tasks.googleapis.com/tasks/v1/users/@me`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `list_task_lists` (read) | GET | `/lists` | — |
| `list_tasks` (read) | GET | `/lists/{task_list_id}/tasks?showCompleted=<bool>&maxResults=<n>` | — (`task_list_id` default `@default`; `limit` default 50, max 100) |
| `create_task` (write) | POST | `/lists/{task_list_id}/tasks` | `title` (optional: `notes`, `due` in RFC3339, `task_list_id`) |
| `complete_task` (write) | PATCH | `/lists/{task_list_id}/tasks/{task_id}` | `task_id` (optional: `task_list_id`) |

- Tasks return `id`, `title`, `status`, `due`, `notes`.
- `complete_task` body: `{"status": "completed"}`.
- `create_task` body: `{"title": ..., "notes": ..., "due": ...}` (only include fields given).

## Workflow

1. Read first: list the task lists, then the tasks in the right list, before creating or completing anything.
2. Writes need user approval: state the exact task title/list (or the task to complete) and get a yes before calling `create_task` / `complete_task`.
3. If a required detail (e.g. task title or which task to complete) is missing, ask the user — never guess it.
4. Report back what was listed, created, or completed, in the user's language.

## Safety rules

- Never invent task titles, IDs, or due dates — only use data the user gave or the API returned.
- Never log, repeat, or share the OAuth token. If the token is expired/revoked, say so and point the user back to the OAuth Playground flow.
- Respect rate limits; do not spam the API.
