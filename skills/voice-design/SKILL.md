---
name: voice-design
description: Design a custom ElevenLabs speaking voice from a text description and get a preview.
version: 0.1.0
---

# Voice Design

> Adapted 12 Nov 2026 from Muse-Skill-Hub (github.com/wahyunuriman999/Muse-Skill-Hub, AGPL-3.0). SkillHub's MCP runtime is NOT needed — this skill documents the service's real public API for direct use.

## What it is

ElevenLabs Voice Design generates a brand-new custom speaking voice from a plain-text description (e.g. "a warm female narrator, calm pace"). This is the **new** part the `spoken-audio` skill does not cover: `spoken-audio` only narrates with existing voices, while this skill **creates** a voice and returns a `generated_voice_id` you can then speak with.

## When to use

- The user asks for a new, different, custom, invented, or generated voice — "give me a voice that sounds like...", "design a voice for my narrator", "I want a different voice".
- After designing, use the returned `generated_voice_id` with the text-to-speech flow to actually speak in that voice.
- Do NOT use when the user just wants narration in a voice that already exists — that is the `spoken-audio` skill.

## Setup & auth

- Env var: `ELEVENLABS_API_KEY` (shared with the text-to-speech driver).
- Get it at https://elevenlabs.io/app/settings/api-keys — sign up at https://elevenlabs.io and copy an API key.
- Connection goes through the `custom_connector_setup` secure flow. NEVER ask for the key in chat, and never put a key value in this file.

## API reference

Base URL: `https://api.elevenlabs.io`

Headers on every call:

```
xi-api-key: <ELEVENLABS_API_KEY>
Content-Type: application/json
```

| Action | Endpoint | Required params | Notes |
|---|---|---|---|
| `design_voice` (write) | `POST /v2/voices/design` with `{"voice_description": "<description>", "text": "<preview_text>"}` | `description` (string, e.g. "a warm female narrator, calm pace"); `preview_text` optional (default: "Hello, this is a preview of my new voice.") | Returns `generated_voice_id` and audio previews. Save the `generated_voice_id` — that is the voice. |

Tips for a good description: name the gender/age feel, tone (warm, authoritative, playful), pace (calm, energetic), and use case (narrator, character, ad read). One or two sentences is enough.

## Workflow

1. Read first: ask the user to describe the voice they want (tone, gender, pace, use case) if they haven't — do not guess a description.
2. Writes need user approval: designing a voice is a write action (it creates a voice on the account and may consume quota) — confirm the exact description and preview text first.
3. Report the `generated_voice_id` and offer to speak a sample in the new voice. If the API returns no previews, say so.

## Safety rules

- Never invent data: if the API returns no voice ID or previews, say so. Do not fabricate a voice ID.
- Never log, display, or share `ELEVENLABS_API_KEY`.
- Do not design a voice that imitates a real, identifiable person without that person's consent.
- Handle errors honestly with the actual error.
