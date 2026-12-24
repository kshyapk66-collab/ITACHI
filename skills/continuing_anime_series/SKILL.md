# Continuing Animated Series Production

## Lock the canon before you generate

- Read the existing canon record and the last delivered batch before you write or generate anything new.

- Write the locked canon in one place before the next batch and keep it unchanged unless the user asks for a change.

- Count script characters separately from the narrator and count background groups separately from named characters.

- List every prop and power in story order and forbid any prop or power from appearing before its introduction scene.

- Confirm language for dialogue, language for subtitles, visual style, and voice for each character before you generate the batch.

- Ask one clear question when a canon fact is missing and do not fill the gap with a new character or prop.

## Build in ordered batches

- Work in small numbered batches and keep every clip in one ordered folder in story order.

- Name each clip with its sequence number and a short scene name so the order survives a later batch.

- State the clip length limit for one generation plainly and explain that a longer video is joined clips rather than one continuous clip.

- Calculate the running total after each batch from delivered clips only and show clip count and total seconds together.

- Keep the same character look, style, and voice pairing across batches and check the newest clip against the previous clip before delivery.

- Restart from the first scene in order when an earlier batch broke canon and say what you removed and what replaced it.

## Script and voice in one pass

- Write the script scene by scene in story order and keep dialogue, narration, and subtitles in the same scene order.

- Assign one stable voice to each script character and one separate voice to the narrator and reuse those pairings in every batch.

- Generate audio scene by scene when a full episode audio run fails and state which scenes succeeded and which scenes are still missing.

- Check the returned audio duration and language before delivery and never present a short narration sample as a full episode.

- Use [Spoken Audio](/opt/muse/skills/spoken-audio/SKILL.md) for narration and voice delivery when its method fits the scene.

## Deliver only what you verified

- Check each delivered clip for character, prop, order, and style before you list it as ready.

- Report completed clips, pending clips, and failed clips as separate counts and never merge them into one total.

- State the verified total seconds and the remaining seconds for the stated target and say plainly when a target needs many more batches.

- Deliver a download folder only after you have listed its contents in order and checked that the list matches the folder.

- Tell the user the next episode date and the next batch step in the same delivery so a continuing series does not stall between episodes.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer a shorter test batch first when a new style or voice pairing is untested so the user can approve it before a long run.

- Offer a narration only version when full animation for a long target would take many batches and the story matters more than footage.

- Ask the user to confirm a canon change in writing before you rewrite earlier scenes so one correction does not silently change the whole series.
