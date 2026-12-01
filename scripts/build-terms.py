"""Builds the plain-text terms file used by the installer's license page and by the app.

Reads "Installer Docs/terms.json" (the CURRENT terms version), then the two Markdown documents
in that version's folder, and writes "v<version> Terms and Privacy.txt" next to them.
Run after adding a new terms version:  python scripts/build-terms.py
Never edits the Markdown sources; every version folder is kept.
"""

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DOCS = ROOT / "Installer Docs"


def md_to_text(md: str) -> str:
    out = []
    for line in md.splitlines():
        if line.startswith("Source:"):
            continue  # internal provenance note, not part of the terms
        if re.match(r"^\|\s*-", line):
            continue  # table separator
        if line.startswith("|"):
            cells = [c.strip() for c in line.strip("|").split("|")]
            line = " - " + " | ".join(cells)
        m = re.match(r"^(#+)\s+(.*)", line)
        if m:
            title = m.group(2)
            line = title.upper() if len(m.group(1)) == 1 else title
            out.append("")
            out.append(line)
            out.append("=" * len(line) if len(m.group(1)) == 1 else "-" * len(line))
            continue
        line = re.sub(r"^>\s?", "", line)
        line = re.sub(r"\[([^\]]+)\]\((mailto:)?([^)]+)\)", lambda x: x.group(1) if x.group(1) in x.group(3) else f"{x.group(1)} ({x.group(3)})", line)
        line = line.replace("**", "").replace("`", "")
        line = re.sub(r"(?<!\w)\*(.+?)\*(?!\w)", r"\1", line)
        out.append(line)
    return "\n".join(out).strip() + "\n"


def main() -> int:
    current = json.loads((DOCS / "terms.json").read_text(encoding="utf-8"))
    version, date = current["version"], current["lastUpdated"]
    folder = DOCS / f"v{version} {date}"
    parts = []
    for name in current["documents"]:
        src = folder / f"v{version} {name}.md"
        if not src.exists():
            print(f"Missing {src}", file=sys.stderr)
            return 1
        parts.append(md_to_text(src.read_text(encoding="utf-8")))

    header = (
        "ENHANCED YOUTUBE DOWNLOADER - TERMS OF USE AND PRIVACY POLICY\n"
        f"Terms version: {version}\n"
        f"Last updated: {date}\n"
        f"Online: {current['termsUrl']}\n"
        f"        {current['privacyUrl']}\n"
        "\n"
        "Please read these terms. You must accept them to install and use the app.\n"
    )
    text = header + "\n\n".join("\n" + p for p in parts)
    target = folder / f"v{version} Terms and Privacy.txt"
    # CRLF + UTF-8 BOM so Notepad and Inno Setup's license page show it correctly
    target.write_bytes(b"\xef\xbb\xbf" + text.replace("\n", "\r\n").encode("utf-8"))
    print(f"Wrote {target.relative_to(ROOT)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
