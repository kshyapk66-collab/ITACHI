# Changelog

Versions follow [Semantic Versioning](https://semver.org).

## 1.0.0, December 2026

Typing fix (write-in-an-app orders now always act: compose, open the app, type it in - never "no access"), god eye mode words switch the eye on, settings menu words open settings, a visibly turning eye, coding abilities, REA reverse engineering, and video editing. The name and design are unchanged.

- A prompt the model composes can now be typed on the owner's word ("Muse AI me prompt likh do"): before, typing only counted as ordered when the words matched the owner's sentence, so every prompt stopped at approval and nothing was written anywhere.
- Typing into another app now clicks inside the field first (UI Automation focus alone gave no caret in browsers/Electron/WinUI apps), finds the prompt/message box when its name differs, releases held hotkey modifiers, sends text in smaller batches with Shift+Enter for new lines (never a send), verifies the field afterwards, and reports failure honestly instead of claiming success.
- The typing bar now checks that Windows really gave it keyboard focus, retries once, and no longer closes on an activation focus flicker.

- Coding abilities, in ITACHI's own code (no outside repo added): `file_read`, `folder_list` and `file_write` create and edit code files inside the owner's own profile folders only (never system folders, hidden folders, secret files, or files that run by themselves); `run_command` runs one PowerShell command to build or test and returns its output, errors and exit code so mistakes can be fixed and run again, with the owner's approval on screen every time; `screen_see` sends a screenshot to the configured cloud vision model and returns the layout, colours, spacing, sections and text, so a shown website design can be rebuilt with `file_write`. When the owner orders a build in their own words ("website banao", "build me an app"), writing its files needs no approval card; anything read on a page or screen still has no authority of its own.

- REA (Reverse Engineer Anything, morluto/rea, MIT) as a `rea` tool: full REA coverage (138 analyze/inspect/compare/audit/trace/capture/observe/decode/list/read commands: Android/APK, .NET, Electron/JS, native PE/ELF/Mach-O binaries, Go/Rust/Dart/Flutter, firmware/kernel, websites, packet captures, SQLite/plist/data files, crashes/traces, desktop apps, read-only ADB device checks, compare/audit/evidence; ITACHI picks the command itself, the owner never names one; setup/uninstall/install/push/start/stop/debug/execute commands are blocked), target inside the owner's profile, run through `npx -y rea-agents@latest` with the owner's approval on screen every time, evidence returned with its limitations and unknowns. Only for the owner's own or permitted software, never cracks or licence bypass. Needs Node.js on the PC; without it ITACHI says so plainly. No REA code is bundled, only the ability to call it.

- Video editing inside the owner's editor app, never by ITACHI itself (owner's order): when asked to edit a video, short or reel, ITACHI opens the installed editor (CapCut, Premiere Pro, Filmora, DaVinci Resolve, or whichever is there) and works frame by frame on its timeline with screen_look/screen_see/press/type_text/scroll - cut, trim, split, text, captions, music, effects, transitions - verifying the screen after every step through to export. Prompt guidance carries each editor's common shortcuts (split, ripple delete, text, auto captions, export) and shorts rules (9:16 1080x1920, big captions, hook in the first second, cut dead silence, voice clear over music, H.264 MP4). If no editor is installed or ITACHI cannot tell which one the owner uses, it says so and asks instead of editing some other way. An `asset_get` tool fetches the resources an edit needs (memes, sound effects, background music, stock video/photo, stickers/GIFs, fonts, subtitles) into Downloads\ITACHI-assets from an exact https address the owner or a read page gave, media/font/subtitle types only (never programs or archives), 200 MB cap, approval on screen every download; prompts put free royalty-free sources first (Pixabay, Pexels, Mixkit), require telling the owner the source/licence, forbid pirated paid material, and have ITACHI import the file into the editor timeline and verify it on screen. Professional standards in the prompt: clean cuts on the beat or sentence end (never half a word or a jump), dead silence removed, even audio with voice clear over music, exactly timed big readable captions, text inside the safe area, natural colour, transitions only where they help, correct export resolution/fps/bitrate, and a full preview check with fixes before exporting.

## 0.9.0, December 2026

First public version.

- Talk or type in English, Hindi and Hinglish, with an optional wake word.
- Day planning, reminders, memory, research with sources, and visual explanations.
- Opens apps and files, controls media, and presses buttons in other windows, under a permission system with a full record and an emergency stop.
- Choice of AI: Gemini, OpenAI, Anthropic, OpenRouter, Groq, any OpenAI-format server, or an offline model.
- Offline voice, hearing and AI models, downloaded inside the app and checked before use.
- Installer for Windows 11 and Windows 10 (version 2004 or newer). Not yet tested on a real Windows 10 PC.
- An original eye design as an alternative to the default one.
