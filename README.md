<div align="center">

# ONE EYE GOD 1.0.0

**A Windows voice assistant you talk to in English, Hindi or Hinglish — it sees your screen, works your PC, writes code, and edits video inside your editor.**

[![Build](https://github.com/kshyapk66-collab/ONE EYE GOD/actions/workflows/build.yml/badge.svg)](https://github.com/kshyapk66-collab/ONE EYE GOD/actions/workflows/build.yml)
[![Licence: MIT](https://img.shields.io/badge/licence-MIT-blue)](LICENSE)
![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)

![The ONE EYE GOD cockpit over the desktop](docs/images/cockpit.jpg)

*The glass cockpit: the red eye at the centre turns as you speak, faster the louder your voice.*

</div>

ONE EYE GOD lives on your desktop as a glass cockpit with a red Sharingan-style eye. Talk to it or type to it, and it does the work on your PC: opens apps, presses buttons, types for you, builds websites, reverse-engineers software, and edits your videos frame by frame inside CapCut, Premiere Pro, Filmora or DaVinci Resolve. It asks before anything that can't be undone.

**Contents:** [How it looks](#how-it-looks) · [What it does](#what-it-does) · [Run it](#run-it) · [Give it an AI](#give-it-an-ai) · [Use it](#use-it) · [Privacy](#privacy) · [Known limits](#known-limits) · [Licence](#licence)

## How it looks

| Research, with its sources | Deep focus, the original golden eye |
|---|---|
| ![Research window with sources and pictures](docs/images/research.jpg) | ![Deep focus mode with the golden twelve-line eye](docs/images/deep-focus.jpg) |
| Ask a question and ONE EYE GOD researches it, shows sources and pictures, and can walk you through it. | Prefer no anime eye? Settings → Behaviour switches to an original golden twelve-line pattern. |

| First steps | The cockpit |
|---|---|
| ![The first settings page, asking for an AI key](docs/images/first-steps.jpg) | ![The ONE EYE GOD cockpit with tasks, memory and the eye](docs/images/cockpit.jpg) |
| First run asks for one AI key, then ONE EYE GOD is ready to talk. | Tasks, memory, plans and the eye, floating over your desktop. |

## What it does

- **Talk or type** in English, Hindi or Hinglish. It answers to its name, or stays silent until you press a key. The red eye's three blades rotate with your voice.
- **Sees your screen.** It reads the buttons, text and fields on screen, and with a vision model it can look at a screenshot and understand layout, colours and spacing — show it a website design and ask for one like it.
- **Works your PC.** Opens apps and files, clicks, scrolls, controls media and windows, and types for you — including a full prompt it writes itself into Notepad or a browser chat box, line breaks and all, without sending it.
- **Writes and builds code.** Creates and edits project files, runs build and test commands, reads the errors, fixes them and re-runs. Say "ek website banao" and it builds one.
- **Reverse-engineers software (REA).** Ask how an app, APK, Electron program or website works and ONE EYE GOD inspects it and reports the evidence, the limits and the unknowns — for your own software or software you have permission to study.
- **Edits video inside your editor.** ONE EYE GOD does not render behind your back: it opens CapCut, Premiere Pro, Filmora or DaVinci Resolve and edits frame by frame on the timeline — clean cuts on the beat, captions, music under your voice, memes and sound effects downloaded and placed for you — then checks the preview before export. Shorts come out 1080×1920.
- **Plans and remembers.** Tasks, deadlines, reminders, memory of what you tell it, mail and calendar reading, news and weather.
- **Asks first.** Anything irreversible — running a command, downloading a file, sending something — shows an approval card first. Every action is recorded, and there is an emergency stop.
- **Your choice of AI.** Gemini, ChatGPT, Claude, OpenRouter, Groq, any OpenAI-format server, or a model on your own graphics card. You bring your own key.

## Run it

Requirements: 64-bit **Windows 11, or Windows 10 version 2004 or newer**, and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) to build. The setup program is not code-signed yet, so Windows SmartScreen may show "Windows protected your PC" the first time: choose **More info**, then **Run anyway**. The signing pipeline is ready and the free SignPath route for open-source projects is documented in [SIGNING.md](SIGNING.md); until the owner is approved there, builds stay unsigned and Windows treats each one as new. Build from source:

```powershell
git clone https://github.com/kshyapk66-collab/ONE EYE GOD.git
cd ONE EYE GOD
.\setup.ps1        # checks this PC, builds if needed, adds a Start menu shortcut
```

`setup.ps1` needs no administrator rights and is safe to run again. Options: `-Desktop` for a desktop shortcut, `-StartWithWindows` to start at sign-in, `-Models` to also download the local offline models (about 9.5 GB), `-Remove` to remove the shortcuts (your data stays).

Every push to `main` is also built by [GitHub Actions](https://github.com/kshyapk66-collab/ONE EYE GOD/actions) on a Windows runner, so the code in this repo is compile-checked.

In Git Bash you can also use `./run.sh` to build and start, and `./test.sh` to run the tests. Architecture: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md). Connecting Google, GitHub or a phone: [docs/INTEGRATIONS.md](docs/INTEGRATIONS.md).

## Give it an AI

You need one of these, set under **Settings → AI** (type `settings` to ONE EYE GOD to open it):

| Service | Where to get a key | Cost |
|---|---|---|
| Google Gemini | https://aistudio.google.com/apikey | has a free tier; also gives ONE EYE GOD its natural voice |
| OpenAI (ChatGPT) | https://platform.openai.com/api-keys | paid by use |
| Anthropic (Claude) | https://platform.claude.com/settings/keys | paid by use |
| OpenRouter | https://openrouter.ai/settings/keys | some models are free |
| Groq | https://console.groq.com/keys | has a free tier |
| Another address | anything that speaks the OpenAI format, such as Ollama or LM Studio | your own |

Paste the key and press Enter. Keys are encrypted for your Windows account and sent only to the service they belong to. **Never show a key in a video or screenshot, and never put one in source code.** Screen vision needs a cloud model that can see images. Reverse engineering needs [Node.js](https://nodejs.org) on the PC.

Without the internet: **Settings → Offline** downloads a voice, speech recognition and an AI model. The last two need an NVIDIA card.

## Use it

| Press | To |
|---|---|
| `Ctrl+Alt+V` | talk; press again to stop |
| `Ctrl+Alt+Space` | type (`Ctrl+Alt+I` if another program uses that) |
| `Ctrl+Alt+H` | open or close the cockpit |
| `Ctrl+Alt+X` | dismiss everything and stop speaking |
| `Ctrl+Alt+Y` / `N` | yes or no when it asks for permission |
| `Ctrl+Alt+End` | emergency stop, until you type `resume` |

Things to try: "Muse AI me prompt likh do", "is jaisi website banao", "ye app kaise kaam karta hai, reverse engineer karke batao", "is video ko short bana do, captions aur music laga do", "what's my plan today". English, Hindi and Hinglish all work.

## Privacy

Your memory, tasks and keys stay on your PC, in `%LOCALAPPDATA%\OneEyeGod`. What you ask goes to the AI service you chose. Mail, memory and earlier chats are kept from an online AI unless you allow it. There is no account and no tracking. Details: [docs/SECURITY.md](docs/SECURITY.md).

## Known limits

- Developed and tested on one Windows 11 PC; Windows 10 is supported by the code but not yet tested on a real one.
- Offline AI and hearing need an NVIDIA card; AMD and Intel cards aren't supported for those.
- Pressing buttons in other apps works best in ordinary Windows apps and sometimes misses; editor timelines are driven by sight, so keep the editor window visible while it edits.
- FFmpeg is needed for cutting silence and making subtitles, and isn't included.

## Contributing

Bug reports, ideas and pull requests are welcome. Start with [CONTRIBUTING.md](CONTRIBUTING.md). Report a security problem [privately](.github/SECURITY.md), not in an issue. Changes are listed in [CHANGELOG.md](CHANGELOG.md).

## Licence

The code is under the [MIT licence](LICENSE); other people's work inside it is listed in [docs/THIRD_PARTY_LICENSES.md](docs/THIRD_PARTY_LICENSES.md). The red Sharingan/Mangekyō eye patterns (the DEVIL EYE mode look) are **not** covered by the MIT licence — this is an unofficial, non-commercial fan project, not connected with the rights holders. Read [NOTICE.md](NOTICE.md) before reusing the eye. The original golden deep-focus eye is covered by MIT and can be chosen in Settings → Behaviour.
