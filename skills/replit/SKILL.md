---
name: replit
description: Read Replit Enterprise workspaces, projects, deployments, and usage, and manage budgets via the Replit Admin API.
version: 0.1.0
---

# Replit

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Replit is a cloud IDE. This skill uses the official **Replit Admin API** for reporting, governance, budgets, deployments, and compliance across Team Workspaces: list workspaces, projects, and deployments, check deployment status and cost/usage, and set budgets.

## When to use

- The user (an Enterprise admin) asks about Replit workspaces, projects, deployments, spend/usage, or budgets.
- Do NOT use for writing or running code in a Repl, or for shell access — the Admin API offers no arbitrary code execution or workspace shell access, and there is no deployment-log API (logs are browser-only, 7-day retention).
- Regular (non-Enterprise) users cannot use this API at all — see Setup.

## Setup & auth

- Env var: `REPLIT_API_KEY`.
- **REQUIRES an Enterprise account admin key.** An account admin on a Replit Enterprise account creates a scoped Admin API key (docs: https://docs.replit.com/teams/admin-api). Regular and Core users cannot create API keys.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the key in chat, and never put a key value in this file.
- Non-Enterprise alternative: the official Replit MCP server at https://mcp.replit.com/server/mcp (OAuth, no Enterprise gate) covers create/find/inspect/update/publish of Replit Apps.
- Auth failure usually means the Enterprise gate, not a typo — say so plainly if a call returns unauthenticated.

## API reference

Base URL: `https://api.replit.com` — OpenAPI: https://api.replit.com/openapi.json

Headers on every call:

```
Authorization: Bearer <REPLIT_API_KEY>
```

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `list_workspaces` (read) | `GET /workspaces?search=&limit=&cursor=` | none (`search`, `limit` default 50, 1–100, `cursor` optional) | Returns workspaces with `id`, `name`, `slug`. |
| `list_projects` (read) | `GET /projects?workspaceId=&search=&hasDeployment=&limit=&cursor=` | none | Filters: `workspace_id` (sent as `workspaceId`), `search`, `has_deployment` (sent as `hasDeployment`). Returns `id`, `name`, `slug`, `workspace_id`, `has_deployment`, `updated_at`. |
| `list_deployments` (read) | `GET /deployments?projectId=&status=&limit=&cursor=` | none | Filters: `project_id` (sent as `projectId`), `status`. Returns `id`, `project_id`, `status`, `url`, `created_at`, `updated_at`. |
| `get_deployment` (read) | `GET /deployments/{deployment_id}` | `deployment_id` | One deployment's status. |
| `get_usage` (read) | `GET /usage?group_by=&start_date=&end_date=&workspace_id=&project_id=` | none | Cost/usage grouped by `member` \| `project` \| `workspace` \| `timeseries`. Dates are `YYYY-MM-DD`. |
| `set_budget` (write) | `POST /budgets` | none (`name`, `amount`, `period` e.g. `monthly`/`quarterly`, `workspace_id`, `scope`, `clear` boolean) | Set, replace, or clear a budget (idempotent desired-state). Needs the `write:budgets` scope. `clear: true` clears the named budget instead of setting it. |

Fallback: every Repl can push to GitHub (Repl → Version control → Connect to GitHub); once pushed, code-level work can go through the `github` skill instead.

## Workflow

1. Read first: `list_workspaces` → `list_projects` → `list_deployments`/`get_deployment` to locate the thing the user means before acting.
2. Writes need user approval: `set_budget` changes spending controls — confirm name, amount, period, and scope first.
3. Report usage and deployment states exactly as returned; never claim a deployment log exists — it does not via this API.

## Safety rules

- Never invent data: if an API returns no workspaces, projects, or deployments, say so. Do not fabricate usage figures or budgets.
- Never log, display, or share `REPLIT_API_KEY`.
- Only access the Enterprise account the key belongs to. Handle errors honestly, including the Enterprise-gate auth failure.
