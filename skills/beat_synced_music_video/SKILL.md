# Build a Beat Synced Music Video From a Song

## Lock the song and the target format

- Confirm the song file the user supplied and keep that file as the audio track in the finished video.

- Name the target format before you build and include size and duration and whether the video is vertical.

- Ask one clear question when the format or the lyric source is unclear and wait for the answer before a long render.

## Detect the beat and plan the cuts

- Detect the beat grid and the phrase boundaries from the song file before you place any scene.

- Cut scenes on phrases of beats and put the single biggest visual change on the main drop.

- Use the beat sync editing skill for frame level cut math when you need exact cut points.

## Transcribe lyrics and filter the lines

- Transcribe the vocal part of the song and keep a confidence note for each line.

- Put only confident lines on screen and keep garbled lines off the video.

- Ask the user to paste the full lyrics when an exact lyric video is requested and the transcript is not confident enough.

## Build scenes and render the video

- Build scene images or short clips for each planned phrase and keep one consistent style across the video.

- Render the video at the locked size and duration with the song file as the audio track.

- Open or play the rendered file and check beat alignment and lyric timing before you deliver it.

## Deliver the finished video

- Name the output folder and the finished file in the same reply as the delivery.

- State the running clip count and the total seconds in the same reply as the delivery.

- Offer a restyle of the same timeline when the user asks for a different visual style.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer a short test render of one phrase first when a new style or a new song is untested so the user can approve it before a long render.

- Reuse the verified beat grid and lyric timing for a restyle instead of detecting them again.

- Ask for pasted lyrics in Roman script when the song language transcribes poorly so the lyric video can be exact.
