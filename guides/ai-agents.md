# Tutorial 3: Add eyd to other AI agents (Codex, Cursor, Gemini CLI, Copilot and more)

**[← All guides](README.md)** · [Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#developers) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

**eyd tutorials:** [1. Install](eyd-install.md) · [2. Add to Claude Code](claude-code.md) · **3. Add to other AI agents** · [4. Prompt library](eyd-prompts.md)

eyd is a normal command-line program, so **any AI agent that can run terminal commands on your PC can
use it**. Claude Code gets a ready-made plugin ([Tutorial 2](claude-code.md)). For every other agent you
add a short block of instructions to the file it reads at the start of each session.

## Contents
1. [Before you start](#before-you-start)
2. [Option A: let the agent set itself up](#option-a-let-the-agent-set-itself-up)
3. [Option B: add the instructions yourself](#option-b-add-the-instructions-yourself)
4. [How to add it to each agent](#how-to-add-it-to-each-agent) (Codex, Cursor, Gemini CLI, Copilot, Windsurf, Cline, Aider, others)
5. [Chat apps (ChatGPT, claude.ai, Gemini)](#chat-apps-chatgpt-claudeai-gemini)
6. [Try it](#try-it)
7. [Troubleshooting](#troubleshooting)

## Before you start

1. Install eyd **with `-SkipPlugin`**: [Tutorial 1](eyd-install.md). Check it with `& "$HOME\.eyd\bin\eyd.exe" doctor`.
2. The agent must run **on your PC** and be allowed to run terminal commands. Cloud agents (for example
   Codex in the cloud, or Copilot's coding agent on GitHub) run on other computers and can't reach eyd.
3. The ready-made instructions are in
   [`packaging/agents/eyd-instructions.md`](../packaging/agents/eyd-instructions.md). They teach the agent the
   commands, the `EYD:` shortcut, to ask before downloading, how to report results, and the safety rules.

## Option A: let the agent set itself up

Open the agent in your project and paste this prompt. Replace `<cloned folder>` with where you cloned
the repository (for example `C:\Users\you\EnhancedYoutubeDownloader`).

```text
Add the EYD (Enhanced YouTube Downloader) instructions to this project so you can use the eyd command-line tool.
1. Read <cloned folder>\packaging\agents\eyd-instructions.md.
2. Add its contents as a new section to the instruction file you read at the start of each session in this project (for example AGENTS.md, GEMINI.md, .github/copilot-instructions.md, or a rules file). Create the file if it doesn't exist. Don't change anything else in it.
3. Make sure "_downloads/" is in this project's .gitignore.
4. Run "$HOME\.eyd\bin\eyd.exe doctor" and show me the result.
Tell me which file you changed.
```

<details>
<summary>Plain text version (for copying by hand)</summary>

Add the EYD (Enhanced YouTube Downloader) instructions to this project so you can use the eyd command-line tool. 1. Read <cloned folder>\packaging\agents\eyd-instructions.md. 2. Add its contents as a new section to the instruction file you read at the start of each session in this project (for example AGENTS.md, GEMINI.md, .github/copilot-instructions.md, or a rules file). Create the file if it doesn't exist. Don't change anything else in it. 3. Make sure "_downloads/" is in this project's .gitignore. 4. Run "$HOME\.eyd\bin\eyd.exe doctor" and show me the result. Tell me which file you changed.

</details>

## Option B: add the instructions yourself

**The short version:** copy one file into the place your agent reads at the start of a session.

1. **Copy the instructions.** Open [`eyd-instructions.md` on GitHub](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/blob/main/packaging/agents/eyd-instructions.md)
   and click the **Copy raw file** button (two overlapping squares, top right of the file). Or copy it from
   your clone: `packaging\agents\eyd-instructions.md`.
2. **Paste it into your agent's instruction file**, at the end. Find your agent below for the exact file and
   a link to its official docs. Create the file if it doesn't exist.
3. **Start a new session** (or reload the instructions, where the agent has a command for it).
4. **Test it** with the prompt in [Try it](#try-it).

To use eyd in **every** project, paste it into the agent's **global** file instead (listed under each agent).

## How to add it to each agent

These file names come from each agent's own docs (checked December 2026). They change from time to time:
if the agent ignores the file, open the linked docs page. Menu names can differ between versions.

### OpenAI Codex CLI
- **This project:** paste into `AGENTS.md` in the project root.
- **All projects:** paste into `~/.codex/AGENTS.md` (`C:\Users\<you>\.codex\AGENTS.md`).
- Codex reads these at the start of every task. Docs: [Custom instructions with AGENTS.md](https://developers.openai.com/codex/guides/agents-md).

### Cursor (agent)
- **This project:** create `.cursor/rules/eyd.mdc` and paste the instructions **below** this header, so the
  rule is always on:
  ```text
  ---
  description: EYD video downloads with the eyd command line
  alwaysApply: true
  ---
  ```
  Or paste into `AGENTS.md` in the project root (Cursor reads it too).
- **All projects:** Cursor Settings › Rules › **User Rules**, paste the instructions.
- Docs: [Cursor rules](https://cursor.com/docs/context/rules).

### Gemini CLI
- **This project:** paste into `GEMINI.md` in the project root.
- **All projects:** paste into `~/.gemini/GEMINI.md`.
- After editing, type `/memory refresh` in Gemini CLI to reload. Docs: [GEMINI.md context files](https://geminicli.com/docs/cli/gemini-md/).

### GitHub Copilot (VS Code agent mode)
- **This project:** paste into `.github/copilot-instructions.md` (create the `.github` folder if needed).
  `AGENTS.md` in the project root also works when the VS Code setting **Chat: Use AGENTS.md File**
  (`chat.useAgentsMdFile`) is on.
- **All projects:** VS Code › Chat › Configure Instructions › user instructions file.
- Docs: [Use custom instructions in VS Code](https://code.visualstudio.com/docs/copilot/customization/custom-instructions).

### Windsurf
- **This project:** create `.windsurf/rules/eyd.md` and paste the instructions; set it to **Always On** in
  Windsurf's Rules panel. `AGENTS.md` in the project root also works.
- **All projects:** Windsurf › Customizations › Rules › **Global**.
- Docs: [Windsurf memories and rules](https://docs.windsurf.com/windsurf/cascade/memories).

### Cline
- **This project:** create `.clinerules/eyd.md` and paste the instructions (every `.md` file in that folder is loaded).
- **All projects:** Cline's Rules panel › **Global Rules**.
- Docs: [Cline rules](https://docs.cline.bot/customization/cline-rules).

### Aider
- Save the instructions as `CONVENTIONS.md` in the project and start Aider with `aider --read CONVENTIONS.md`.
- **Every session:** add `read: CONVENTIONS.md` to `.aider.conf.yml` (project) or `~/.aider.conf.yml`.
- Docs: [Specifying coding conventions](https://aider.chat/docs/usage/conventions.html).

### Any other agent
- Many agents read **`AGENTS.md`** in the project root ([agents.md](https://agents.md/) lists them). Try that first.
- Otherwise look for "rules", "custom instructions" or "memory" in the agent's docs.
- Or paste the instructions at the start of a chat: that always works for that conversation.

### Quick reference

| Agent | This project | All projects | Docs |
|---|---|---|---|
| Claude Code | the eyd plugin ([Tutorial 2](claude-code.md)) | same (user scope) | [Install plugins](https://code.claude.com/docs/en/plugins/install) |
| OpenAI Codex CLI | `AGENTS.md` | `~/.codex/AGENTS.md` | [AGENTS.md](https://developers.openai.com/codex/guides/agents-md) |
| Cursor | `.cursor/rules/eyd.mdc` or `AGENTS.md` | Settings › Rules › User Rules | [Rules](https://cursor.com/docs/context/rules) |
| Gemini CLI | `GEMINI.md` | `~/.gemini/GEMINI.md` | [GEMINI.md](https://geminicli.com/docs/cli/gemini-md/) |
| GitHub Copilot (VS Code) | `.github/copilot-instructions.md` or `AGENTS.md` | user instructions file | [Custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions) |
| Windsurf | `.windsurf/rules/eyd.md` or `AGENTS.md` | Global rules | [Rules](https://docs.windsurf.com/windsurf/cascade/memories) |
| Cline | `.clinerules/eyd.md` | Global rules | [Rules](https://docs.cline.bot/customization/cline-rules) |
| Aider | `CONVENTIONS.md` + `--read` | `~/.aider.conf.yml` | [Conventions](https://aider.chat/docs/usage/conventions.html) |
| Other | `AGENTS.md`, or paste into the chat | | [agents.md](https://agents.md/) |

## Chat apps (ChatGPT, claude.ai, Gemini)

Chat apps in a browser can't run programs on your PC, so they can't call eyd. You can still combine them:

1. Run eyd yourself, for example
   `& "$HOME\.eyd\bin\eyd.exe" get "<link>" start=1:00 end=1:30 frames=every:15 sheet subs`.
2. Upload the contact sheet (`sheet_*.png`) and/or the transcript (`transcript_*.txt`) from
   `_downloads\eyd\<video>\` to the chat.
3. Ask your question. Each tile on the sheet is labelled with its frame number and time, so the chat can
   point to exact moments.

## Try it

In your agent, type:

```text
EYD: https://www.youtube.com/watch?v=aqz-KE-bpKQ | start=0:10 | end=0:20 | frames=keyframes | sheet
```

It should run `eyd get` and report the clip path, 1920x1080, 60 fps, 10 seconds, 600 frames and the
contact sheet. Without `EYD:` ("download the first 10 seconds of <link>") it should ask before
downloading. More examples: [Tutorial 4: Prompt library](eyd-prompts.md).

## Troubleshooting

| Problem | Fix |
|---|---|
| The agent downloads with its own method (yt-dlp, Python…) | The instructions weren't loaded: check the file name for your agent in [How to add it to each agent](#how-to-add-it-to-each-agent), start a new session, or paste the block into the chat |
| "eyd is not recognized" | Use the full path `$HOME\.eyd\bin\eyd.exe`, or add it to PATH ([Tutorial 1](eyd-install.md#run-it-from-anywhere-optional)) |
| The agent can't run commands | Allow terminal commands in the agent's settings (each agent asks differently) |
| The agent runs in the cloud | eyd only works for agents running on the same PC |
| Downloads fail | `eyd doctor`, then `eyd update`; see [Tutorial 1 › Troubleshooting](eyd-install.md#troubleshooting) |
