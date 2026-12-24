---
name: instagram-messages
description: Read and send Instagram DMs via the Meta Graph API — list conversations and reply to them.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Instagram Messages

## What it is

Instagram direct messages, used through the real Instagram Messaging API on the Meta Graph API (`https://graph.facebook.com/v21.0`). List DM conversations and send replies. This is separate from the `instagram` connector, which does NOT cover DMs.

## When to use

- The user asks about their Instagram DMs: who's messaged, what a conversation says, or sending a DM reply.
- Do NOT use for posts, reels, comments, or profile management — use the `instagram` connector for those.

## Setup & auth

- Env var: `INSTAGRAM_PAGE_TOKEN` — a Facebook Page access token with the `instagram_manage_messages` permission. (A `FACEBOOK_ACCESS_TOKEN` with that scope can be reused.)
- Requirements: an Instagram business or creator account linked to a Facebook Page, and a Meta app token granted `instagram_manage_messages`.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the token in chat, and never put a token value in any file.

## API reference

Base URL: `https://graph.facebook.com/v21.0`
Auth: the Page access token is passed as the `access_token` query param on each call.

| Action | Method / endpoint | Required params |
|---|---|---|
| `list_conversations` — DM conversations (participants, snippet, updated_time) | `GET /me/conversations` with `platform=instagram`, `fields=participants,snippet,updated_time`, `limit` (default 20, max 50) | — |
| `send_message` — send a DM (write, needs user approval); returns `message_id` | `POST /me/messages` with `recipient={"id": <recipient_id>}` and `message={"text": <text>}` (both JSON-encoded params) | `recipient_id` (the Instagram user ID / IGSID of the other participant), `text` |

Notes: `list_conversations` lists conversations, not individual messages — read the conversation to see its messages. The recipient ID comes from a conversation's `participants`, never guessed.

## Workflow

1. Read first: `list_conversations` to find the right conversation and confirm the recipient before sending anything.
2. Writes need user approval: show the exact recipient and message text, get a yes, then `send_message`.
3. Report back with the conversation/recipient and the returned `message_id`.

## Safety rules

- Never invent conversations, participants, or message text — if the API returns nothing, say so.
- Never log, display, or share the Page token. DMs are private: only access what the user asked for, and don't share their content beyond the user.
- Sending a DM is a write: always confirm first, and confirm the recipient — a DM sent to the wrong person can't be unsent.
