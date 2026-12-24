---
name: healthex
description: Ask questions about your HealthEx medications, lab results, and other health records.
version: 0.1.0
---

# HealthEx

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

HealthEx holds the user's clinical records — medications, lab results, vitals, and other health data. This skill answers questions about those records (e.g. "what medications am I on?", "what did my last labs show?").

**Important: this is NOT a REST API.** HealthEx exposes its clinical tools over its official MCP server. This skill connects to that MCP server and calls its tools — it does not make direct HTTP calls to HealthEx endpoints.

## When to use

- The user asks about their medications, lab results, vitals, or other health records stored in HealthEx.
- Do NOT use for general medical advice, diagnosis, or treatment decisions — only for reading the user's own records.

## Setup & auth

- Env var: `HEALTHEX_AUTH_TOKEN`
- Where the user gets it: from their HealthEx account at https://healthex.io.
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, never put a token value in this file or in any message.
- MCP server: `https://api.healthex.io/mcp` (Streamable HTTP transport). Authenticate with `Authorization: Bearer <HEALTHEX_AUTH_TOKEN>`.

## API reference

Connect to the MCP server above, initialize a session, then use its tools:

| Action | What it does | Params |
|---|---|---|
| `list_tools` | List the clinical tools HealthEx exposes (tool names + descriptions) | — |
| `call_tool` | Call a HealthEx tool | `tool` (string, required — e.g. `get_medications`, `get_labs`, `get_vitals`), `arguments` (object, default `{}`) |

The exact tool set is server-defined and can change — always call `list_tools` first to see what is available, then call the matching tool with the arguments it expects. Known tools include `get_medications`, `get_labs`, and `get_vitals`.

## Workflow

1. If not connected, explain the user needs to connect their HealthEx account via the secure setup flow; never claim access you cannot verify.
2. Call `list_tools` first to discover the available clinical tools.
3. Call the relevant tool for the user's question and report what it returns.
4. Reads only — there is no write action in this skill.

## Safety rules

- Health data is sensitive: report only what the user asked for, to the user only. Never share, log, or forward health records to anyone else.
- Never invent medications, lab values, or vitals. Report exactly what the tool returned; if a tool errors or returns nothing, say so plainly.
- Never log or share credentials. Never put the auth token in a file, message, or URL.
