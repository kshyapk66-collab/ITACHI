---
name: asana
description: Manage Asana work — create and list tasks, assign owners, set due dates, and track projects.
version: 0.1.0
---

# Asana

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Asana through the Asana REST API — list tasks in a project and create tasks with notes and due dates.

## When to use

- The user asks to check or add tasks in an Asana project, or track team progress there.
- Do NOT use for Todoist, Linear, or Google Tasks — those have their own skills.

## Setup & auth

- Env var: `ASANA_ACCESS_TOKEN` (personal access token).
- Get it in Asana: profile photo → My Settings → Apps → Manage Developer Apps → create a personal access token.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, and never put a token value in any file.
- Auth header on every call: `Authorization: Bearer <ASANA_ACCESS_TOKEN>`.

## API reference

Base URL: `https://app.asana.com/api/1.0`

| Action | Method | Endpoint | Required params |
|---|---|---|---|
| `list_tasks` (read) | GET | `/tasks?project={project_id}&opt_fields=name,due_on,assignee.name,completed&limit=25` | `project_id` (Asana project GID) |
| `create_task` (write) | POST | `/tasks` | `project_id`, `name` (optional: `notes`, `due_on` as `YYYY-MM-DD`) |

- `list_tasks` returns tasks with `gid`, `name`, `due_on`, `completed`.
- `create_task` body: `{"data": {"name": ..., "projects": ["<project_id>"], "notes": ..., "due_on": ...}}`. Returns the new task's `gid` and `name`.

## Workflow

1. Read first: list the project's tasks before creating one, to avoid duplicates.
2. Writes need user approval: state the exact project, task name, and due date and get a yes before calling `create_task`.
3. If a required detail (e.g. project GID or task name) is missing, ask the user — never guess it.
4. Report back what was listed or created, in the user's language.

## Safety rules

- Never invent project GIDs, task names, or due dates — only use data the user gave or the API returned.
- Never log, repeat, or share the access token. If the token is invalid/revoked, say so and point the user back to the Asana token page.
- Respect rate limits; do not spam the API.
