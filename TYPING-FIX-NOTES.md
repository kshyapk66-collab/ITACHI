# ONE EYE GOD typing fix

Original 0.9.0 kept as-is except typing. The real fault: a prompt is composed by the model, but
`type_text` only counted as the owner's order when the typed words matched the owner's sentence
(80%+) with no line break, so every prompt stopped at Guardian approval and nothing was typed,
in Notepad or anywhere else.

Changed files:

- `src/OneEyeGod.Core/Mind/Sight.cs` — `Onscreen.TypingWanted`: the owner ordering writing
  ("Muse AI me prompt likh do", "Notepad me daal do", "write a prompt in Notepad", Hindi too).
- `src/OneEyeGod.Service/Tools.cs` — an explicit writing order allows typing the model-composed
  prompt, multi-line included. Dictated-text rules unchanged. Password/protected fields,
  Observer mode and a "never" permission still refuse.
- `src/OneEyeGod.Hands/Hands.cs` — real click into the field (SetFocus alone gave no caret in
  browsers/Electron), prompt/message-box fallback when the field name differs, editable-focus
  check, modifier release, slower Unicode batches, read-back verification, ValuePattern
  fallback, honest failure. Line breaks are Shift+Enter, so typing never sends.
- `src/OneEyeGod.Hands/Win.cs` — "Muse AI" finds the browser window titled "Muse".
- `src/OneEyeGod.Service/Voice/Conversation.cs` — waits for the owner's whole sentence before
  judging the order.
- `src/OneEyeGod.Spatial/Typing.cs` + `src/OneEyeGod.Shell/Interop/Native.cs` — the typing bar
  verifies it really got the keyboard and retries once.
- `tests/OneEyeGod.Tests/SightTests.cs` — writing-order phrases covered.
- Name and version unchanged.
- `src/OneEyeGod.Spatial/Oculus.cs` — the Sharingan wheel now turns visibly with the voice (before: one turn in ~49 seconds, so it looked still while speaking).

Not proven on a real Windows PC yet: build the installer, install, then say
"Muse AI me prompt likh do" and "Notepad me prompt likh do" and check both fill the box
without sending.


## Coding abilities added (23 December 2026)

Design, name and version unchanged; no outside repo copied in. New tools in
`src/OneEyeGod.Service/Tools.cs`: `file_read` / `folder_list` / `file_write` (owner's profile
folders only, secret and self-running files refused, size caps, undo restores the old file),
`run_command` (PowerShell, working folder, time limit, output + errors + exit code returned;
Guardian `command.run` still asks approval every time, summary shows the command), and
`screen_see` (screenshot via `Ocr.Save` to the configured cloud vision model; honest refusal
when cloud AI is off). `Onscreen.BuildWanted` in `Sight.cs` recognises a build order in
English/Hinglish/Hindi; Guardian then allows that file write without a card, mirroring the
typing rule. Workflow taught in both prompts: screen_see a design -> file_write the files ->
run_command build/test -> read errors -> fix.

Test on the PC: "ek website banao" (files should appear in Documents), open a design and say
"is jaisi website banao" (needs cloud AI with a vision model on), and ask it to build/test
something (one approval tap per command).

## REA ability (23 Dec 2026)

- `rea` tool in `src/OneEyeGod.Service/Tools.cs`: REA (Reverse Engineer Anything,
  morluto/rea, MIT) analyze/inspect/doctor commands only, target inside the
  owner's profile, via `npx -y rea-agents@latest`, approval card every run
  (command.run), evidence capped, limitations/unknowns reported honestly.
  Own/permitted software only, no cracks or licence bypass. Needs Node.js;
  missing Node is reported plainly. No REA code bundled.
- Prompts (`Assistant.cs`, `Voice/Conversation.cs`) teach when to use REA.

## REA full coverage (23 Dec 2026, owner order: saari abilities)

- `rea` allowlist expanded from 8 to 138 verified commands (names taken from
  the REA skill references and rea-study docs, not invented): doctor, analyze*,
  inspect-* (Android, .NET/managed, PE/ELF/Mach-O/native, Go/Rust/Dart/IL2CPP/
  Erlang/Python/V8/WASM/EVM/GPU/model, firmware/kernel, web, packet/pcap,
  SQLite/plist/keyed-archive/asset-catalog/NTFS/signal, crash/IPS/playwright,
  Electron, desktop, ADB read-only), compare-*, audit-release-exposure,
  trace-*, capture-* (screen/scenario/process), observe-*, decode-*,
  extract-artifact/firmware, recover-javascript-sources, match/resolve native,
  search/read bytes, list-* targets, project-*-application-graph,
  pull-adb-file/package, collect-adb-bugreport, evidence/analysis views,
  reconstruction ledger/coverage.
- Blocked on purpose: setup/uninstall, install/uninstall/push/start/stop ADB,
  debug-with-gdb/rizin, execute-rizin-command, annotate, environment
  build/serve/export, evidence-import. Destructive or state-changing REA
  commands never run from ONE EYE GOD.
- Target (when given) must exist inside the owner's profile (SafePath);
  doctor/list commands need no target. Approval card every run, summary shows
  the command. Prompts teach ONE EYE GOD to choose the command itself when the
  owner asks how an app/website/feature works or to clone/rebuild it.


## Video editing (added 23 Dec 2026, corrected same day)

- Owner's correction: ONE EYE GOD must NOT edit video by itself (no FFmpeg
  direct-edit tool; one was briefly added and removed the same day).
  Editing always happens inside a real editor app on the PC - CapCut,
  Premiere Pro, Filmora, DaVinci Resolve, whichever is installed -
  frame by frame on its timeline.
- Prompts (Assistant.cs, Voice/Conversation.cs) teach: app_open the
  editor, clip on timeline, screen_look/screen_see to see timeline and
  preview, press/type_text/scroll for cut/trim/split/text/captions/
  music/effects/transitions, verify screen after every step, through
  export/render. Per-editor shortcuts in prompt (split, ripple delete,
  text tool, auto captions, export). Shorts: 9:16 1080x1920, big
  captions, hook first second, cut silence, voice over music, H.264.
- No editor installed / unsure which: say plainly and ask, never edit
  another way, never claim done until screen/exported file shows it.
- Repo findings (abilities only, no code copied): MIT video-edit skills
  exist (social-media-skills/video-editing-skill, MMhaidra/edit-reel,
  waseemnasir2k26/reelforge) but they edit directly with FFmpeg, which
  the owner rejected; hoodini/yuv-studio is AGPL, not used.
- Resources: `asset_get` downloads memes/SFX/music/stock/stickers/GIFs/
  fonts/subtitles into Downloads/ONE EYE GOD-assets (exact https address from
  owner or a read page only, media/font/subtitle extensions only, never
  executables/archives, 200 MB cap, approval card every download, summary
  shows source host + file). Prompts: free royalty-free sources first
  (Pixabay, Pexels, Mixkit, YouTube Audio Library), tell owner source +
  licence, never pirated paid content; then import into the editor and
  place on timeline, verify on screen.
- Professional standards (owner: "clean clean touch, pro level"):
  cuts on beat/sentence end, no half words/jhatka; dead silence out;
  even audio, voice over music; captions exact timing, big, readable;
  text in safe area; natural colour; transitions only where needed;
  correct export resolution/fps/bitrate; full preview check + fix
  before export.
