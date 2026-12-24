# Deliver in the Requested Format

## Lock the format before you build

- Read the user request again and name the source type before you build anything.

- Write down the target format, size, duration, and whether sound stays in.

- Ask one clear question when the format is unclear and do not convert the work to a different format while you wait.

- Check the platform the user named and name the size and the file type that platform needs.

## Keep every supplied asset

- List each file the user supplied and mark what each file must become in the finished work.

- Use the supplied file itself in the finished work and do not redraw it or replace it with a new version.

- Check that each supplied asset is present in the finished work and that its sound and length match the source.

- Say plainly before delivery when a supplied asset cannot be used and offer the next step instead of dropping it silently.

## List every file needed to use it

- List each file and download and tool the user needs to run or open the finished work.

- Check each listed item exists or can be reached before you give the steps.

- Give the steps only after the list is complete and never present a partial list as the full setup.

- Correct a missing item plainly as soon as you find it and name the item and the step it changes.

## Check the app form before you call it ready

- Search the app code for a browser launch call before you call a desktop app ready.

- Treat an app that opens a browser tab as a web app and never call it a desktop app.

- Confirm the app opens its own desktop window before you say it is ready.

- Label the delivery unverified and name the exact window check you could not run when you cannot see the window on Windows.

- Tell the user what runtime the window needs when the window cannot open on your machine.

## Check first run defaults before you deliver a setup

- Read the upstream readme, config and launcher defaults and list everything the first run downloads by default, such as a container image, model packs and runtimes, with the total size.

- Separate what downloads by default from what the user can choose later, and never present the setup file size or the first image size as the full first run cost.

- Compare the default packs and the stated requirements against the machine the user will run it on, including graphics memory, graphics card generation, system memory and free disk space.

- Change the launcher default to the lite or minimal pack before you deliver when the default pack does not fit that machine, or hold the download link and offer that rebuild choice first.

- State the setup size, the verified first run download total, what stays optional and the hardware fit verdict in the delivery reply itself.

- Label the first run cost unverified and do not call the setup ready to run when you could not verify the default download total.

## Verify before you deliver

- Open or play the finished file and check its type and size and duration and sound against the request.

- State what you tested on your own machine and what still needs testing on the user machine.

- Deliver the finished file only after the check passes and name the folder and the file in the same reply.

- Keep a still image or a preview as an extra only and never offer it as the finished work when the user asked for video or sound.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer a short test version first when a new format or conversion is untested so the user can approve it before a long build.

- Ask the user to confirm the target screen size when the request names more than one device.

- Offer the finished work in a second size as well when the user may need it on another screen.
