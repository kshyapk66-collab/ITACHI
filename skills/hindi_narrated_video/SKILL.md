# Narrate Video in Hindi Without Language Flips

## Sample voices before you rebuild

- After the user rejects one voice, stop rebuilding the full video and send two or three short samples of the same sentence in different human sounding Hindi voices.

- Label each sample with its voice name and keep the sentence identical across samples so the user compares voices and not words.

- Wait for the user to pick one voice before you rebuild the full video and use only the picked voice in that rebuild.

- When every sample is rejected, ask the user to record the narration or to name a voice to try next instead of rebuilding with another unapproved voice.

- Send samples as small audio files and keep each sample short enough to listen to in one pass.

## Write the script in one language

- Write the full narration script in the language the video starts in before you generate any audio.

- Transliterate every English term into that language script, for example write game role names in Devanagari when the narration is Hindi, so the voice does not switch language mid sentence.

- Read the finished script and scan for any Latin script word that would make the voice change accent or language.

- Keep on screen text in the same language as the narration unless the user asks for a different language on screen.

- When a term has no natural transliteration, ask the user how to say it before you generate the full narration.

## Verify facts before you render

- List every factual claim in the narration script before you generate audio or render video, such as a result, a score, a date, a venue, or a qualification, and write each claim next to the source that proves it.

- Check each claim against a live or primary source, such as the official tournament page or the source channel the user named, and do not rely on memory or on an earlier draft of the script.

- Mark any claim you cannot prove as unverified and do not render a video that contains it until you have checked it or the user has confirmed the wording.

- When a check proves a claim wrong, correct the script first and tell the user the old wording, the corrected wording, and the source, before you render again.

- State which claims you checked and which source proved each one in the same reply as the finished video, so a wrong fact cannot reach the user upload unnoticed.

## Lock the format after a rejection

- Name the format the user asked for, such as animation type or map type, and build only that format.

- When the user rejects a format outright, stop building that format and do not rebuild it in a later version unless the user asks for it again.

- Record the rejected format and the approved format in the same reply so the next version starts from the approved one.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer user recorded narration when no generated voice sounds human enough.

- Keep one approved voice for a series so later episodes sound the same.

- Send a short clip with the approved voice before the full episode when the episode is long.
