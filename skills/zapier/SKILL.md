---
name: zapier
description: Trigger Zapier Zaps by POSTing a JSON payload to a Zapier Catch Hook webhook URL.
version: 0.1.0
---

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

# Zapier

## What it is

Zapier automation, triggered through a Zapier Webhooks "Catch Hook". One action: POST a JSON payload to the Zap's webhook URL, which fires the Zap and runs its steps across other apps.

## When to use

- The user wants to fire a specific Zap (e.g. log something to a sheet, notify another app, kick off a multi-app workflow) and the Zap is set up with a Catch Hook trigger.
- Do NOT use for building or editing Zaps, or for reading Zapier data — this skill only triggers an existing Catch Hook Zap.

## Setup & auth

- Env var: `ZAPIER_WEBHOOK_URL` — the full webhook URL of the Zap's Catch Hook trigger (looks like `https://hooks.zapier.com/hooks/catch/...`).
- Where to get it: in Zapier, create a Zap with trigger "Webhooks by Zapier" → "Catch Hook", and copy the webhook URL it gives you. Each Zap has its own URL — this skill holds one URL; a different Zap needs its own URL.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the URL in chat as a secret to paste into files, and never put the URL value in any file. (The URL itself is the credential: anyone with it can trigger the Zap.)

## API reference

No base URL — the webhook URL IS the endpoint.
Auth: none beyond the URL itself (the URL is secret and unguessable).

| Action | Method / endpoint | Required params |
|---|---|---|
| `trigger_zap` — fire the Zap (write, needs user approval); returns the Zap's response | `POST <ZAPIER_WEBHOOK_URL>` with the JSON payload as the request body | `payload` (JSON object for the Zap; none required, but an empty payload fires the Zap with no data) |

## Workflow

1. Confirm what the Zap does and what data it needs before firing — a triggered Zap runs real actions in other apps.
2. Writes need user approval: show the exact payload, get a yes, then `trigger_zap`.
3. Report back with the Zap's response. If the Zap fails downstream, report the response verbatim — the webhook call itself only proves the Zap was triggered.

## Safety rules

- Never invent payload data — only send fields the user supplied or that were read from a real source.
- Never log, display, or share the webhook URL. Treat it as a credential.
- Triggering a Zap is a write with side effects in other apps: always confirm first, and never trigger the same Zap twice by accident (check the response before retrying).
