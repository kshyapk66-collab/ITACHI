# hermes-self-improve

Think first, learn after every task, and turn experience into reusable skills — Hermes Agent pattern, installed inside Muse.

## Source

- Repo: NousResearch/hermes-agent, ~267,500 stars, MIT licence.
- Local copy: `~/workspace/custom-skills/hermes-agent-source` (467 MB, 29,311 files, cloned 2026-12-03).
- What it ships (pre-learned, not personal memory): 14 core skill areas in `skills/` (apple, autonomous-ai-agents, creative, devops, email, media, note-taking, productivity, research, social-media, software-development, web) and 23 optional skill areas in `optional-skills/` (blockchain, communication, data-science, finance, gaming, health, mcp, mlops, payments, security, smart-home, etc.).
- Learning engine: `agent/learn_prompt.py` (`/learn` — turn what was just done into a reusable skill), `agent/learning_graph.py`, `agent/learning_mutations.py`, `agent/memory_manager.py` (persistent memory across sessions), `agent/skill_bundles.py`.

## The habit (use every turn)

1. Analyse first, never just say "haan" — give 2–3 options, own recommendation first.
2. After each task, ask: what did I learn, what skill should I write or update, what mistake must not repeat?
3. Write/update a skill only if verification passes. Keep the skill lean: one SKILL.md index + references/ for detail.
4. Skill authoring (Hermes HARDLINE): name lowercase-hyphenated, <=64 chars; description ONE sentence, <=60 chars, no marketing words, no repeating the skill name.
5. Remember across sessions: durable facts, preferences, decisions go in MEMORY.md; skills go in `~/workspace/custom-skills/`.

## Already learned (pre-installed, from this owner)

- Verify before claiming done: check the render / run / file output first.
- Don't repeat the same explanation again and again; keep replies short, just build and deliver. One question at a time.
- When the owner re-pastes a spec, stop asking and build it in one pass.
- A delivered batch counts only when its folder, its running clip count and seconds, and one retrieval point are stated in the same reply.
- Tokens / API keys / passwords pasted in chat must never be used, stored, or repeated — owner enters them only themselves, then resets them.
- Live Discord server changes are the bot's job, not manual work. Bot code is my job.
- Owner replies in Hinglish (Roman script), not Devanagari.

## Companion skill

- `analyze-and-advise` — the same habit in short form, already installed alongside this one.
