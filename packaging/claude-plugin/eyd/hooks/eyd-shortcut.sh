#!/usr/bin/env bash
# UserPromptSubmit hook: if the prompt starts with "EYD:", tell Claude to run the eyd skill now.
# Prints nothing (and changes nothing) for every other prompt. Never blocks a prompt.
input="$(cat)"
if printf '%s' "$input" | grep -qiE '"prompt"[[:space:]]*:[[:space:]]*"[[:space:]]*EYD[[:space:]]*:'; then
  cat <<'EOF'
EYD shortcut: this prompt starts with "EYD:". Use the eyd skill (Enhanced YouTube Downloader) now and run it straight away: do NOT ask "Do you want me to run the Enhanced YouTube Downloader (EYD) skill on this?". The text after the colon is the input (a link, a video name or a topic) plus optional "| key=value" parameters. Still ask the user to pick when a name or topic matches several videos.
EOF
fi
exit 0
