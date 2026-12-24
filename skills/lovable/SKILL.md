---
name: lovable
description: Manage and deploy Lovable AI-built projects via the official Lovable REST API.
version: 0.1.0
---

# Lovable

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Lovable is an AI app builder. This skill manages and deploys **existing** Lovable projects through the official Lovable REST API — list workspaces and projects, get project status, publish (deploy), update name/visibility, and send build messages to the project's AI agent. AI project creation and editing are officially routed to the Lovable MCP server (https://mcp.lovable.dev, OAuth, all plans) — the REST API does not cover them.

## When to use

- The user asks to list their Lovable workspaces/projects, check a project's status or preview URL, publish a project, rename it, change its visibility, or send a build instruction to its AI agent.
- Do NOT use for creating a brand-new Lovable project — that goes through the Lovable MCP server, not this API.

## Setup & auth

- Env var: `LOVABLE_API_KEY` (format `lov_...`).
- Get it in Lovable under **Workspace settings → Access tokens**. **REQUIRES a Business or Enterprise plan plus a workspace owner/admin role.** Free/Pro workspaces cannot create API keys.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the key in chat, and never put a key value in this file.
- Plan gate: if the workspace plan does not include API access, the API returns `402 payment_required`. Report that plainly ("this workspace needs a Business/Enterprise plan for API access") and point the user to the Lovable MCP server instead.

## API reference

Base URL: `https://api.lovable.dev/v1` — docs: https://docs.lovable.dev/integrations/lovable-api

Headers on every call:

```
Lovable-API-Key: <LOVABLE_API_KEY>
Lovable-Version: 2026-09-11
```

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `list_workspaces` (read) | `GET /v1/workspaces` | none | Returns workspaces with `id`, `name`, `plan`, `role`. |
| `list_projects` (read) | `GET /v1/workspaces/{workspace_id}/projects?limit=&cursor=` | `workspace_id` (`limit` optional, default 50, 1–100; `cursor` for pagination) | Returns projects with `id`, `name`, `status`, `visibility`, `preview_url`, `screenshot_url`, `created_at`, `updated_at`. |
| `get_project` (read) | `GET /v1/projects/{project_id}` | `project_id` | One project's status, publish state, preview/screenshot URLs. |
| `publish_project` (write) | `POST /v1/projects/{project_id}/deployments` | `project_id` (`config` optional object) | Returns the accepted deployment (202) with `deployment_id`, `status`, `url`. **Poll `get_project` for publish state — the API exposes no deployment-status endpoint.** |
| `update_project` (write) | `PATCH /v1/projects/{project_id}` | `project_id` (`visibility`: `private` / `workspace_view` / `public`; `name`) | Update visibility and/or name. |
| `send_project_message` (write) | `POST /v1/projects/{project_id}/messages` | `project_id`, `message` | Send a chat/build message to the project's AI agent. |

Fallback: Lovable projects can sync to GitHub (Project settings → GitHub → Connect); once synced, code-level work can go through the `github` skill instead.

## Workflow

1. Read first: `list_workspaces` → `list_projects` → `get_project` to find the right project before any write.
2. Writes need user approval: publishing, updating, and messaging a project all change live state — confirm the exact project and action first.
3. After `publish_project`, poll `get_project` to report the actual publish state; never claim a deploy finished just because it was accepted.

## Safety rules

- Never invent data: if an API returns no projects, say so. Do not fabricate URLs or deploy states.
- Never log, display, or share `LOVABLE_API_KEY`.
- Only access workspaces the user's key can see. Handle errors honestly — including the 402 plan gate, reported in plain words.
