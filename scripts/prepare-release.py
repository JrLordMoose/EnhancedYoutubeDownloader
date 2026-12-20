"""Release helper for Enhanced YouTube Downloader (used by the Release Version Manager agent).

  python scripts/prepare-release.py bump  X.Y.Z --notes path/to/whats-new.md [--title "Short title"]
      - checks X.Y.Z is higher than the current version (Directory.Build.props)
      - replaces the current version in every version location (Directory.Build.props, setup.iss,
        build-installer.ps1, README.md, docs/index.html)
      - adds a CHANGELOG.md entry (What's new bullets + terms version)
      - adds the release's post to docs/blog.html (newest first, NEW badge moves to it)

  python scripts/prepare-release.py blog X.Y.Z [--date YYYY-MM-DD]
      - adds (or backfills) the docs/blog.html post from the CHANGELOG.md entry; skips if present

  python scripts/prepare-release.py notes X.Y.Z
      - after build-installer.ps1: writes release/release-notes-vX.Y.Z.md for `gh release create`
        with What's new, the terms line, download links with real file sizes, and the hidden
        terms marker the app reads (<!-- terms-version: 1.0 | terms-updated: 2026-12-01 -->)

The what's-new file is plain Markdown bullets ("- Added ..."), written for users.
Nothing here publishes anything: pushing and `gh release create` happen only after approval.
"""

import argparse
import json
import re
import sys
from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
REPO = "JrLordMoose/EnhancedYoutubeDownloader"
VERSION_FILES = ["Directory.Build.props", "setup.iss", "build-installer.ps1", "README.md", "docs/index.html", "docs/downloads.html"]
CHANGELOG = ROOT / "CHANGELOG.md"


def current_version() -> str:
    text = (ROOT / "Directory.Build.props").read_text(encoding="utf-8")
    return re.search(r"<Version>([\d.]+)</Version>", text).group(1)


def as_tuple(v: str):
    return tuple(int(x) for x in v.split("."))


def terms() -> dict:
    return json.loads((ROOT / "Installer Docs" / "terms.json").read_text(encoding="utf-8"))


def last_changelog_terms_version():
    if not CHANGELOG.exists():
        return None
    m = re.search(r"^Terms: v([\w.]+)", CHANGELOG.read_text(encoding="utf-8"), re.M)
    return m.group(1) if m else None


def read_bullets(path: Path):
    bullets = [l.strip()[2:].strip() for l in path.read_text(encoding="utf-8").splitlines()
               if l.strip().startswith(("- ", "* "))]
    if not bullets:
        sys.exit(f"No '- ' bullet lines found in {path}")
    return bullets


def replace_keep_endings(path: Path, old: str, new: str) -> int:
    raw = path.read_bytes()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = raw.decode("utf-8-sig")
    pattern = re.compile(r"(?<![\d.])" + re.escape(old) + r"(?![\d])")
    text, count = pattern.subn(new, text)
    path.write_bytes((b"\xef\xbb\xbf" if bom else b"") + text.encode("utf-8"))
    return count


def bump(args):
    old, new = current_version(), args.version
    if not re.fullmatch(r"\d+\.\d+\.\d+", new):
        sys.exit("Version must look like X.Y.Z")
    if as_tuple(new) <= as_tuple(old):
        sys.exit(f"{new} is not higher than the current version {old}")
    bullets = read_bullets(Path(args.notes))

    for rel in VERSION_FILES:
        n = replace_keep_endings(ROOT / rel, old, new)
        print(f"  {rel}: {n} replacement(s)")
        if n == 0:
            sys.exit(f"Expected the current version {old} in {rel}")

    t = terms()
    previous_terms = last_changelog_terms_version()
    changed = previous_terms is not None and previous_terms != t["version"]
    terms_line = f"Terms: v{t['version']} (last updated {t['lastUpdated']})" + (
        f" - CHANGED from v{previous_terms}, users must accept them again" if changed else
        (" - unchanged" if previous_terms else " - first versioned terms"))

    entry = [f"## v{new} - {date.today().isoformat()}" + (f" - {args.title}" if args.title else ""), ""]
    entry += [f"- {b}" for b in bullets]
    entry += ["", terms_line, ""]
    head = "# Changelog\n\nUser-facing changes per release. The app's update dialog shows the \"What's New\" bullets from each GitHub release.\n\n"
    body = CHANGELOG.read_text(encoding="utf-8").split("\n", 1)[1].lstrip() if CHANGELOG.exists() else ""
    body = re.sub(r"^User-facing changes.*?\n\n", "", body, flags=re.S)
    CHANGELOG.write_text(head + "\n".join(entry) + "\n" + body, encoding="utf-8")
    print(f"Bumped {old} -> {new}; CHANGELOG.md updated ({terms_line})")
    add_blog_post(new)


def changelog_entry(version: str):
    """(date, title, bullets) of a CHANGELOG.md entry."""
    text = CHANGELOG.read_text(encoding="utf-8")
    m = re.search(rf"^## v{re.escape(version)} - (\d{{4}}-\d{{2}}-\d{{2}})(?: - ([^\r\n]*))?\r?\n(.*?)(?=^## |\Z)", text, re.M | re.S)
    if not m:
        sys.exit(f"No CHANGELOG.md entry for v{version}")
    bullets = [l[2:].strip() for l in m.group(3).splitlines() if l.startswith("- ")]
    if not bullets:
        sys.exit(f"CHANGELOG.md entry for v{version} has no '- ' bullets")
    return date.fromisoformat(m.group(1)), (m.group(2) or "").strip(), bullets


def add_blog_post(version: str, released: date | None = None):
    """Adds the release to docs/blog.html (newest first, NEW badge moves to it). Safe to re-run."""
    import html
    blog = ROOT / "docs" / "blog.html"
    text = blog.read_text(encoding="utf-8")
    anchor = "v" + version.replace(".", "-")
    if f'id="{anchor}"' in text:
        print(f"  docs/blog.html: v{version} already has a post")
        return
    day, title, bullets = changelog_entry(version)
    day = released or day
    items = "\n".join(f"                        <li>{html.escape(b, quote=False)}</li>" for b in bullets)
    heading = f"Version {version}" + (f": {html.escape(title, quote=False)}" if title else "")
    post = f"""            <!-- v{version} Release -->
            <article class="blog-post-card" id="{anchor}">
                <div class="blog-post-header">
                    <span class="badge-new">NEW</span>
                    <h2 class="blog-post-title">{heading}</h2>
                    <p class="blog-post-meta">Released: {day.strftime('%B')} {day.day}, {day.year}</p>
                </div>
                <div class="blog-post-content">
                    <h3>What's New</h3>
                    <ul>
{items}
                    </ul>
                    <div class="blog-post-actions">
                        <a href="downloads.html" class="btn btn-primary">Download the latest version</a>
                        <a href="https://github.com/{REPO}/releases/tag/v{version}" class="btn btn-secondary" target="_blank" rel="noopener noreferrer">Release notes</a>
                    </div>
                </div>
            </article>

"""
    text = re.sub(r"\n\s*<span class=\"badge-new\">NEW</span>", "", text)  # only the newest post is NEW
    first = re.search(r"^ *<!-- (v[\d.]+ Release|Announcement)", text, re.M)
    if not first:
        sys.exit("docs/blog.html: no '<!-- vX.Y.Z Release -->' post to insert before")
    blog.write_text(text[:first.start()] + post + text[first.start():], encoding="utf-8")
    print(f"  docs/blog.html: added the v{version} post")


def blog_cmd(args):
    add_blog_post(args.version, date.fromisoformat(args.date) if args.date else None)


def notes(args):
    v = args.version
    if current_version() != v:
        sys.exit(f"Directory.Build.props says {current_version()}, not {v}. Run 'bump' first.")
    text = CHANGELOG.read_text(encoding="utf-8")
    m = re.search(rf"^## v{re.escape(v)}\b.*?$(.*?)(?=^## v|\Z)", text, re.M | re.S)
    if not m:
        sys.exit(f"No CHANGELOG.md entry for v{v}")
    section = m.group(1)
    bullets = [l for l in section.splitlines() if l.startswith("- ")]
    terms_line = next((l for l in section.splitlines() if l.startswith("Terms:")), "")

    exe = ROOT / "release" / f"EnhancedYoutubeDownloader-Setup-v{v}.exe"
    zip_ = ROOT / "release" / f"EnhancedYoutubeDownloader-{v}.zip"
    for f in (exe, zip_):
        if not f.exists():
            sys.exit(f"Missing {f.relative_to(ROOT)} - run build-installer.ps1 first")
    mb = lambda f: f"{f.stat().st_size / 1024 / 1024:.2f} MB"
    t = terms()
    base = f"https://github.com/{REPO}/releases/download/v{v}"
    changed = "CHANGED" in terms_line

    out = [
        "## What's New", "", *bullets, "",
        "## Terms of Use and Privacy Policy", "",
        (f"The terms were updated to **version {t['version']}** (last updated {t['lastUpdated']}). "
         "The update dialog shows them and asks you to accept before updating." if changed else
         f"Terms version {t['version']} (last updated {t['lastUpdated']}). "
         "You'll only be asked to accept them again when they change."),
        f"Read online: [Terms of Use]({t['termsUrl']}) · [Privacy Policy]({t['privacyUrl']})", "",
        "## Installation", "",
        f"**[Download EnhancedYoutubeDownloader-Setup-v{v}.exe]({base}/EnhancedYoutubeDownloader-Setup-v{v}.exe)** ({mb(exe)})", "",
        "Already installed? The app offers this update automatically (Settings > General > Check for updates now).", "",
        "You may see a Windows SmartScreen warning: click \"More info\", then \"Run anyway\".", "",
        f"Auto-update package: `EnhancedYoutubeDownloader-{v}.zip` ({mb(zip_)})", "",
        "### macOS and Linux (beta)", "",
        "Added by the **Build Linux & macOS** workflow after this release is published:", "",
        f"- macOS Apple Silicon: [EnhancedYoutubeDownloader-{v}-macos-arm64.dmg]({base}/EnhancedYoutubeDownloader-{v}-macos-arm64.dmg)",
        f"- macOS Intel: [EnhancedYoutubeDownloader-{v}-macos-x64.dmg]({base}/EnhancedYoutubeDownloader-{v}-macos-x64.dmg)",
        f"- Linux x64: [EnhancedYoutubeDownloader-{v}-linux-x64.AppImage]({base}/EnhancedYoutubeDownloader-{v}-linux-x64.AppImage)"
        f" (or [.tar.gz]({base}/EnhancedYoutubeDownloader-{v}-linux-x64.tar.gz))", "",
        "macOS: on first launch, open System Settings > Privacy & Security > Open Anyway. "
        "Linux: make the AppImage executable (`chmod +x`), then open it. "
        f"Full steps: [macOS](https://github.com/{REPO}/blob/main/guides/macos.md) · [Linux](https://github.com/{REPO}/blob/main/guides/linux.md) · "
        "[all download options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html)", "",
        "## Links", "",
        f"- [Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)",
        f"- [Report issues](https://github.com/{REPO}/issues)", "",
        f"<!-- terms-version: {t['version']} | terms-updated: {t['lastUpdated']} -->",
    ]
    target = ROOT / "release" / f"release-notes-v{v}.md"
    target.write_text("\n".join(out) + "\n", encoding="utf-8")
    print(f"Wrote {target.relative_to(ROOT)}")


def main():
    p = argparse.ArgumentParser()
    sub = p.add_subparsers(dest="cmd", required=True)
    b = sub.add_parser("bump"); b.add_argument("version"); b.add_argument("--notes", required=True); b.add_argument("--title")
    n = sub.add_parser("notes"); n.add_argument("version")
    g = sub.add_parser("blog"); g.add_argument("version"); g.add_argument("--date", help="YYYY-MM-DD, default: CHANGELOG date")
    args = p.parse_args()
    {"bump": bump, "notes": notes, "blog": blog_cmd}[args.cmd](args)


if __name__ == "__main__":
    main()
