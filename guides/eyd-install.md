# Tutorial 1: Install eyd (the command-line downloader for AI agents)

**[← All guides](README.md)** · [Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#developers) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

**eyd tutorials:** **1. Install** · [2. Add to Claude Code](claude-code.md) · [3. Add to other AI agents](ai-agents.md) · [4. Prompt library](eyd-prompts.md)

> **Who is this for?** Developers who want an AI coding agent (Claude Code, Codex, Cursor, Gemini CLI,
> GitHub Copilot and others) to download videos, cut clips, pull frames and get transcripts.
> If you just want to save videos, use the [desktop app](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html)
> or the [web app](https://enhanced-youtube-downloader-web.onrender.com/) instead: no setup needed.

**eyd** is a command-line version of Enhanced YouTube Downloader. It downloads a video or only part of
it, extracts frames, makes contact sheets and transcripts, and prints the result as JSON (file paths,
real frame rate, resolution, duration), which AI agents can read.

## Contents
1. [What you need](#what-you-need)
2. [Option A: let your AI agent install it](#option-a-let-your-ai-agent-install-it)
3. [Option B: install it yourself](#option-b-install-it-yourself)
4. [Check that it works](#check-that-it-works)
5. [Run it from anywhere (optional)](#run-it-from-anywhere-optional)
6. [Update](#update)
7. [Uninstall](#uninstall)
8. [Troubleshooting](#troubleshooting)
9. [Next steps](#next-steps)

## What you need

| | Why | Get it |
|---|---|---|
| Windows 10 or 11, 64-bit | eyd's installer is Windows-only for now | |
| .NET 9 SDK | builds eyd | [dotnet.microsoft.com/download/dotnet/9.0](https://dotnet.microsoft.com/download/dotnet/9.0) |
| Git (or the source ZIP) | gets the source code | [git-scm.com](https://git-scm.com/download/win), or **Code › Download ZIP** on [GitHub](https://github.com/JrLordMoose/EnhancedYoutubeDownloader) |
| The desktop app (optional) | eyd then uses its sign-in settings and its yt-dlp when that copy is newer | [Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html) |

Nothing needs administrator rights. yt-dlp, FFmpeg, ffprobe and a JavaScript runtime are set up for you.

## Option A: let your AI agent install it

Open your AI coding agent (Claude Code, Codex, Cursor's agent, Gemini CLI…) in any folder and paste this
prompt. The agent shows you each command before running it, so you stay in control.

```text
Install the eyd command-line tool from Enhanced YouTube Downloader on this Windows PC.
1. Check that git and the .NET 9 SDK are installed ("git --version", "dotnet --list-sdks"). If one is missing, stop and tell me where to download it.
2. Clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git into my home folder (or run "git pull" if it's already there).
3. In that folder, run: powershell -ExecutionPolicy Bypass -File .\tools\EydCli\install.ps1
   If you are not Claude Code, add -SkipPlugin at the end.
4. Run "$HOME\.eyd\bin\eyd.exe doctor" and show me the result.
Don't download any videos yet. Follow guides/eyd-install.md in that repository if anything is unclear.
```

<details>
<summary>Plain text version (for copying by hand)</summary>

Install the eyd command-line tool from Enhanced YouTube Downloader on this Windows PC. 1. Check that git and the .NET 9 SDK are installed ("git --version", "dotnet --list-sdks"). If one is missing, stop and tell me where to download it. 2. Clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git into my home folder (or run "git pull" if it's already there). 3. In that folder, run: powershell -ExecutionPolicy Bypass -File .\tools\EydCli\install.ps1 (if you are not Claude Code, add -SkipPlugin at the end). 4. Run "$HOME\.eyd\bin\eyd.exe doctor" and show me the result. Don't download any videos yet. Follow guides/eyd-install.md in that repository if anything is unclear.

</details>

## Option B: install it yourself

Open **PowerShell** (Start menu › type *PowerShell*) and run these one at a time.

**1. Get the source code**

```powershell
cd $HOME
git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
cd EnhancedYoutubeDownloader
```

No Git? On [GitHub](https://github.com/JrLordMoose/EnhancedYoutubeDownloader) click **Code › Download ZIP**,
unzip it into your user folder and `cd` into the unzipped folder instead.

**2. Run the installer**

For **Claude Code** (installs the tool and the plugin):

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\EydCli\install.ps1
```

For **any other AI agent** (only the tool):

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\EydCli\install.ps1 -SkipPlugin
```

`-ExecutionPolicy Bypass` lets this one script run even if Windows blocks scripts by default. It
changes nothing permanently.

What it does:
1. Builds `eyd.exe` into `C:\Users\<you>\.eyd\bin`.
2. Puts yt-dlp, FFmpeg, ffprobe and QuickJS next to it (downloads FFmpeg and ffprobe the first time).
3. Runs `eyd doctor` to check everything.
4. Without `-SkipPlugin`: installs the **eyd** plugin for Claude Code. Start a new Claude Code session afterwards.

## Check that it works

```powershell
& "$HOME\.eyd\bin\eyd.exe" doctor
```

Every tool should show a path. Then a short real test (10 seconds of an open-licence film, into
`_downloads\eyd\` in the current folder):

```powershell
& "$HOME\.eyd\bin\eyd.exe" get "https://www.youtube.com/watch?v=aqz-KE-bpKQ" start=0:10 end=0:20 frames=keyframes sheet
```

The JSON result should show `"fps": 60`, a 10-second duration, 600 frames and a contact sheet
(a `sheet_keyframes….png` file). Run it again: it finishes in about a second, from the cache.

## Run it from anywhere (optional)

To type `eyd` instead of the full path, add the folder to your user PATH (new terminals only):

```powershell
[Environment]::SetEnvironmentVariable("Path", [Environment]::GetEnvironmentVariable("Path", "User") + ";$HOME\.eyd\bin", "User")
```

The Claude Code plugin doesn't need this; it always uses the full path.

## Update

```powershell
cd $HOME\EnhancedYoutubeDownloader
git pull
powershell -ExecutionPolicy Bypass -File .\tools\EydCli\install.ps1
```

Add `-SkipPlugin` if you used it before. yt-dlp updates on its own schedule: run
`eyd update` when YouTube downloads start failing (eyd also tries one update by itself).

## Uninstall

```powershell
claude plugin uninstall eyd@eyd-tools
claude plugin marketplace remove eyd-tools
Remove-Item -Recurse -Force "$HOME\.eyd"
```

The first two lines are only for Claude Code. The last line deletes eyd, its tools and its cache
(`~/.eyd/cache`). Your results in each project's `_downloads\` folder stay; delete them yourself if
you don't need them. Remove `.eyd\bin` from PATH if you added it.

## Troubleshooting

| Problem | Fix |
|---|---|
| `dotnet` not recognized / "no .NET SDKs were found" | Install the **.NET 9 SDK** (not just the runtime), open a new PowerShell, run the installer again |
| "running scripts is disabled on this system" | Use the `powershell -ExecutionPolicy Bypass -File …` form shown above |
| `eyd doctor` shows a tool as missing | Run the installer again; it re-downloads FFmpeg/ffprobe. Or install the desktop app, which eyd also uses |
| A download fails with "Sign in to confirm…" or "age-restricted" | Set up sign-in in the desktop app (Settings › Advanced › Authentication, see the [Cookies Guide](../COOKIES_GUIDE.md)), or add `--browser firefox` |
| Downloads suddenly fail for every video | `eyd update` (updates yt-dlp), then try again |
| "frame budget" error | You asked for too many frames (over 1,000). Use a shorter range, `frames=every:10` or `frames=keyframes` |
| The agent says it can't find eyd | Check that `$HOME\.eyd\bin\eyd.exe` exists; give the agent the full path |

More: [Command reference](../tools/EydCli/README.md) · [Report a bug](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform)

## Next steps

- **Claude Code:** [Tutorial 2: Add to Claude Code](claude-code.md)
- **Codex, Cursor, Gemini CLI, Copilot, Windsurf or another agent:** [Tutorial 3: Add to other AI agents](ai-agents.md)
- **Ready-made prompts:** [Tutorial 4: Prompt library](eyd-prompts.md)

Only download what you have the right to download, and respect each site's terms. eyd is meant for
private research and reference ([Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5)).
