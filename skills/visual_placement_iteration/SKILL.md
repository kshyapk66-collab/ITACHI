# Iterate a Visual Placement in One Visible Move

## Translate the correction into a number before you move anything

- Read the user correction again and write down the direction and the size they asked for in their own words before you change anything.

- Convert the size they asked for into canvas units from the image size and record the current coordinates of the element so the move is a number and not a guess.

- State plainly what the literal move would do and where the element would land when that landing place matters.

- Ask one clear question when the literal move would leave the place it should mark and wait for the user choice instead of shipping a small move and hoping it is enough.

- Keep the reference image the user supplied beside the current version and check the target area on it before you decide the new coordinates.

## Make one visible move and show it

- Move the element by the full amount the user asked for in a single version instead of repeating small nudges after each correction.

- Stop nudging after the user repeats the same directional correction a second time and make one clearly visible move or ask for the exact target coordinates.

- Put every other placement fix for the same element into the same version so one version carries one complete change.

- State the old coordinates and the new coordinates in the same reply and name the version so the user can check the change without hunting for it.

- Send a preview the user can open and see and send a smaller file or a cropped zoom when the first preview was too large to view.

## Verify against the reference before you ship

- Check the new position against the user reference image and check that the element sits on the place it should mark.

- Check that the label sits clear of nearby place names and that the pin size still reads at the preview size.

- Compare the new version with the previous version side by side before delivery and say what changed and what stayed the same.

- Tell the user what to look at in the preview so one look confirms the move or shows the next correction.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer the user a choice of two marked positions on one preview when the exact target is unclear so one reply settles it.

- Offer a zoomed crop of the target area alone when the full image hides the detail the user is judging.
