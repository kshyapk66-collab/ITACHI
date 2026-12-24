---
name: slack
description: Work with Slack via its Web API — list channels, read channel history, and send messages.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Slack

## What it is

Slack team messaging, used through the real Slack Web API (`https://slack.com/api`). List workspace channels, read recent messages from a channel, and send messages to a channel.

## When to use

- The user asks about Slack channels, recent messages, or wants a message posted to a Slack channel.
- Do NOT use for unrelated chat apps or for Slack admin/billing tasks — this skill covers channels and messages only.

## Setup & auth

- Env var: `SLACK_BOT_TOKEN` — a Bot User OAuth Token, starts with `xoxb`.
- Where to get it: create a Slack app at https://api.slack.com/apps, install it to the workspace, and copy the Bot User OAuth Token. The app needs scopes for the actions used (e.g. `channels:read` / `channels:history` to read, `chat:write` to send). The token only sees channels the bot has been added to — invite the bot to a channel before reading or posting there.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in any file.

## API reference

Base URL: `https://slack.com/api`
Auth: `Authorization: Bearer <SLACK_BOT_TOKEN>`, `Content-Type: application/json`.
Every response has an `ok` field — if `ok` is `false`, the `error` field is the real reason; report it, don't guess.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_channels` — list workspace channels (id, name, member count) | `GET /conversations.list` with `types=public_channel,private_channel`, `limit=50` | — |
| `read_channel` — read recent messages (ts, user, text) | `GET /conversations.history` with `channel`, `limit` (default 10, max 50) | `channel_id` (e.g. `C012AB345CD`) |
| `send_message` — post a message (write, needs user approval) | `POST /chat.postMessage` with JSON `{"channel", "text"}`; returns `ts` and `channel` | `channel_id`, `text` |

## Workflow

1. Read first: `list_channels` to find the channel ID, then `read_channel` to see recent history before replying or summarising.
2. Writes need user approval: show the exact channel and message text, get a yes, then `send_message`.
3. Report back with the channel name, message timestamp (`ts`), and any API error verbatim.

## Safety rules

- Never invent channel IDs, messages, or users — if the API returns nothing, say so.
- Never log, display, or share the bot token.
- Only access workspaces/channels the user has authorised. Sending a message is a write: always confirm first.
