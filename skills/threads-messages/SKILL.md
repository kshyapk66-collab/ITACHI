---
name: threads-messages
description: Read Threads reply conversations via the Threads API — list replies and view the conversation around a thread.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Threads Messages

## What it is

Threads reply conversations, used through the real Threads API (`https://graph.threads.net/v1.0`).

**Plain limitation: the Threads API has NO DM inbox endpoints.** There is no way to list a DM inbox, read DM threads, or send a DM through the API. This skill only covers what the API actually supports: replies on a thread and the reply conversation around it.

## When to use

- The user asks about replies on one of their Threads posts, or the conversation around a thread.
- Do NOT use for Threads DMs — they are not available via the API, and no endpoint here can do them. Do NOT use for posting threads or profile management either.

## Setup & auth

- Env var: `THREADS_ACCESS_TOKEN` — a Threads user access token (shared with the `meta-threads` driver).
- Where to get it: create a Meta app at https://developers.facebook.com, add the Threads use case, and authorise with the `threads_basic` scope.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in any file.

## API reference

Base URL: `https://graph.threads.net/v1.0`
Auth: the access token is passed as the `access_token` query param on each call.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_replies` — replies on one of your threads (id, text, username, timestamp, like_count) | `GET /{thread_id}/replies` with `fields=id,text,username,timestamp,like_count` | `thread_id` (the Threads post ID) |
| `get_conversation` — the reply conversation around a thread (id, text, username, timestamp) | `GET /{thread_id}/conversation` with `fields=id,text,username,timestamp` | `thread_id` (the Threads post ID) |

## Workflow

1. Read first: get the thread/post ID from the user or from the `meta-threads` skill, then `list_replies` or `get_conversation`.
2. No writes exist in this skill — nothing to approve.
3. Report back with the reply text, author username, and timestamp. If the user actually wanted DMs, say plainly that the Threads API doesn't expose them.

## Safety rules

- Never invent threads, replies, or usernames — if the API returns nothing, say so.
- Never log, display, or share the access token.
- Never claim DM access exists: if asked for a Threads DM inbox, state the API limitation instead of improvising.
