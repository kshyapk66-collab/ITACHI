---
name: linear
description: Track engineering work in Linear — create and list issues, set priorities, and follow project status.
version: 0.1.0
---

# Linear

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Linear through the Linear GraphQL API — list recent issues and create new issues in a team.

## When to use

- The user asks to check or file engineering issues/bugs in Linear, or follow project status there.
- Do NOT use for Asana, Todoist, or Google Tasks — those have their own skills.

## Setup & auth

- Env var: `LINEAR_API_KEY` (personal API key).
- Get it in Linear: Settings → API → Personal API keys → create a key.
- The connection goes through the `custom_connector_setup` secure flow — NEVER ask for the key in chat, and never put a key value in any file.
- Auth header on every call: `Authorization: <LINEAR_API_KEY>` (raw key, no `Bearer` prefix), `Content-Type: application/json`.

## API reference

Base URL (single GraphQL endpoint): `https://api.linear.app/graphql` (POST, JSON body `{"query": ..., "variables": {...}}`)

| Action | Operation | Required params |
|---|---|---|
| `list_issues` (read) | Query `issues(first: $first, orderBy: updatedAt) { nodes { id identifier title state { name } priority } }` | — (`limit` default 10, max 25) |
| `create_issue` (write) | Mutation `issueCreate(input: $input) { success issue { id identifier title } }` with `input: { teamId, title, description }` | `team_id` (Linear team UUID), `title` (optional: `description`) |

- `list_issues` returns issues with `id`, `identifier` (e.g. `ENG-123`), `title`, `state.name`, `priority`.
- GraphQL `errors` in the response mean the call failed — report the error, don't present partial data as success.

## Workflow

1. Read first: list recent issues before creating one, to avoid duplicates.
2. Writes need user approval: state the exact team, title, and description and get a yes before calling `create_issue`.
3. If a required detail (e.g. team UUID or title) is missing, ask the user — never guess it.
4. Report back the issue identifier (e.g. `ENG-123`) on creation, or a summary of issues when listing.

## Safety rules

- Never invent team UUIDs, issue IDs, or titles — only use data the user gave or the API returned.
- Never log, repeat, or share the API key. If the key is invalid/revoked, say so and point the user back to Linear Settings → API.
- Respect rate limits; do not spam the API.
