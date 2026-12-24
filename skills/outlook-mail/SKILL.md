---
name: outlook-mail
description: Read, search, and send messages in the user's Outlook Mail via Microsoft Graph.
version: 0.1.0
---

# Outlook Mail

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Manages the user's Outlook Mail — list/search inbox messages and send emails — via the Microsoft Graph API.

## When to use

- The user asks about their Outlook mail: what's in the inbox, search for a message, or send an email.
- Do NOT use for calendar or contacts — see the `outlook-calendar` and `outlook-contacts` skills. Do NOT use for Gmail.

## Setup & auth (shared Microsoft Graph setup)

This is the shared setup for all three Outlook skills (`outlook-calendar`, `outlook-contacts`, `outlook-mail`) — they all use the same token.

- Env var: `MICROSOFT_ACCESS_TOKEN` (shared across all three Outlook skills — connect once, all three work).
- Where the user gets it: register an app at https://portal.azure.com (Microsoft Entra) with the delegated scopes below, complete OAuth2, and use the resulting access token. For quick testing, mint a token in Graph Explorer at https://developer.microsoft.com/graph/graph-explorer.
- Scopes: `Calendars.ReadWrite` (outlook-calendar), `Contacts.ReadWrite` (outlook-contacts), `Mail.ReadWrite` + `Mail.Send` (outlook-mail). Request all of them in one app registration so a single token covers everything; read-only calls need only the matching `.Read` scope.
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the token in chat, never put a token value in this file or in any message.
- Auth: `Authorization: Bearer <MICROSOFT_ACCESS_TOKEN>` + `Content-Type: application/json` on every call.

## API reference

Base URL: `https://graph.microsoft.com/v1.0/me`

| Action | Endpoint | Params |
|---|---|---|
| `list_messages` | `GET /messages` (query: `$top`, `$orderby=receivedDateTime desc`, `$select=id,subject,from,receivedDateTime,bodyPreview`, optional `$search="<query>"`) | `query` (string — search keywords), `limit` (integer, default 20, max 100) |
| `send_mail` | `POST /sendMail` with JSON `{"message": {"subject", "body": {"contentType": "Text", "content"}, "toRecipients": [{"emailAddress": {"address"}}]}}` | `to`, `subject`, `body` (all required) |

Messages return `id`, `subject`, `from` (email address), `receivedDateTime`, and `bodyPreview`.

## Workflow

1. If not connected, explain the user needs to connect their Microsoft account via the secure setup flow (shared token — connecting once covers all three Outlook skills).
2. Read first: call `list_messages` to find the message/thread before replying or acting on it.
3. Writes need user approval: sending email is a communication action — confirm recipient, subject, and body with the user before `send_mail`. Never send mail the user did not approve verbatim.

## Safety rules

- Never invent messages, senders, or email addresses — report only what the API returned.
- Never send email without the user's explicit confirmation of recipient, subject, and body.
- Never log or share credentials. Never put the access token in a file, message, or URL.
