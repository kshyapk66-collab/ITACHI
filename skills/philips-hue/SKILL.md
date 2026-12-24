---
name: philips-hue
description: List and control Philips Hue lights on the local network via the Hue Bridge.
version: 0.1.0
---

# Philips Hue

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

Controls Philips Hue smart lights through the Hue Bridge **local API** on the user's own network — list lights and their state, turn lights on/off, and set brightness.

Note: despite the upstream manifest calling this "Hue Remote API v2", the real implementation is the **local Bridge API** (plain HTTP to the bridge on the LAN, `http://<bridge-ip>/api/<username>/...`). There is no cloud/Remote API involved, and it only works when the bridge is reachable on the local network.

## When to use

- The user asks to check, turn on/off, dim, or brighten their Hue lights.
- Do NOT use for rooms, scenes, or devices other than lights — this skill only covers individual lights.

## Setup & auth

- Env vars: `HUE_BRIDGE_IP` and `HUE_USERNAME`.
- How the user gets them:
  1. Find the bridge IP at https://discovery.meethue.com (or from the router / Hue app).
  2. Press the physical link button on the Hue Bridge.
  3. Within ~30 seconds, run: `curl -X POST http://<bridge-ip>/api -d '{"devicetype":"skillhub"}'` — the response contains a `username`. That is `HUE_USERNAME`.
- Connection goes through the `custom_connector_setup` secure flow — NEVER ask for the username in chat, never put credential values in this file or in any message.

## API reference

Base URL: `http://<HUE_BRIDGE_IP>/api/<HUE_USERNAME>` (plain HTTP, local network only)

| Action | Endpoint | Params |
|---|---|---|
| `list_lights` | `GET /lights` | — |
| `set_light` | `PUT /lights/{light_id}/state` with JSON body `{"on": true/false, "bri": 1–254}` | `light_id` (string, required), `on` (boolean), `brightness` (integer, 1–254; clamped to that range) |

`list_lights` returns each light with `id`, `name`, `on` (from `state.on`), and `bri` (from `state.bri`).

## Workflow

1. If not connected, explain the user needs the bridge IP + username via the secure setup flow (link-button step above).
2. Read first: call `list_lights` to get light IDs and current state — never guess a light ID.
3. Writes need user approval: `set_light` changes a physical device, so confirm which light and what state/brightness before calling it.

## Safety rules

- Never invent light IDs, names, or states — read them from `list_lights` first.
- Never log or share credentials. Never put the bridge IP/username in a message beyond what the user already knows.
- Only control lights the user asked about; never toggle lights as a test without asking.
