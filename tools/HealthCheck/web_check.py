"""Monthly web app check: asks the LIVE web app about every site in web-sites.json.

For each site that does not open on the server, it also runs the desktop app's bundled
yt-dlp from this PC (no cookies) to tell a server-only block (desktop route still works)
from a site-wide break.

    python tools/HealthCheck/web_check.py --out <folder> [--ytdlp src/Desktop/yt-dlp.exe] [--base-url URL]

Writes web-results.json and web-results.md to --out. Exit code 1 when an 'expected: pass'
site fails, a 'refused'/'gated' site stops showing its message, or the server is down.
Never sends cookies or sign-ins anywhere.
"""
import argparse, json, subprocess, sys, time, urllib.error, urllib.request
from pathlib import Path

HERE = Path(__file__).resolve().parent
UA = "EYD-HealthCheck/1.0"


def post_info(base, url):
    req = urllib.request.Request(base.rstrip("/") + "/api/info", data=json.dumps({"url": url}).encode(),
                                 headers={"Content-Type": "application/json", "User-Agent": UA}, method="POST")
    start = time.time()
    try:
        with urllib.request.urlopen(req, timeout=90) as r:
            return r.status, json.loads(r.read() or b"{}"), time.time() - start
    except urllib.error.HTTPError as e:
        body = e.read()
        try:
            data = json.loads(body or b"{}")
        except ValueError:
            data = {"error": body[:200].decode(errors="replace")}
        return e.code, data, time.time() - start
    except Exception as e:  # network, timeout
        return 0, {"error": f"{type(e).__name__}: {e}"}, time.time() - start


def local_check(ytdlp, url):
    if not ytdlp or not Path(ytdlp).exists():
        return None
    try:
        p = subprocess.run([ytdlp, "--skip-download", "--no-playlist", "--no-warnings", "-J", url],
                           capture_output=True, text=True, timeout=120)
    except subprocess.TimeoutExpired:
        return {"ok": False, "error": "timeout"}
    if p.returncode == 0:
        return {"ok": True}
    err = next((l for l in p.stderr.splitlines() if "ERROR:" in l), p.stderr.strip()[-200:])
    return {"ok": False, "error": err[:300]}


def judge(site, status, data):
    exp, msg = site["expected"], (data.get("error") or "")
    if status == 0:
        return "DOWN", "server unreachable"
    if exp == "pass":
        if status == 200 and (data.get("hasVideo") or not site.get("needsVideo")):
            return "PASS", ""
        if status == 200:
            return "FAIL", "opened but offered audio only"
        return "FAIL", msg
    if exp == "site-limited":
        return ("PASS", "") if status == 200 else ("LIMITED", msg)
    if exp == "refused":
        return ("PASS", "refused with desktop-app message") if status == 400 and "desktop app" in msg.lower() \
            else ("CHANGED", f"HTTP {status}: {msg or 'opened (block lifted? re-add the site)'}")
    if exp == "gated":
        if status == 422 and "sensitive" in msg.lower():
            return "PASS", "sensitive/age-restricted message shown"
        if status == 200:
            return "CHANGED", "opened without sign-in (the site changed?)"
        return "CHANGED", f"HTTP {status}: {msg}"
    return "FAIL", f"unknown expected '{exp}'"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", required=True)
    ap.add_argument("--ytdlp", default=str(HERE.parent.parent / "src" / "Desktop" / "yt-dlp.exe"))
    ap.add_argument("--base-url")
    ap.add_argument("--sites", default=str(HERE / "web-sites.json"))
    a = ap.parse_args()

    cfg = json.loads(Path(a.sites).read_text(encoding="utf-8"))
    base = a.base_url or cfg["baseUrl"]
    out = Path(a.out); out.mkdir(parents=True, exist_ok=True)

    results = []
    for i, site in enumerate(cfg["sites"]):
        if i:
            time.sleep(4)  # stay under the server's 20 lookups/minute limit
        status, data, secs = post_info(base, site["url"])
        verdict, note = judge(site, status, data)
        local = None
        if verdict != "PASS" and site["expected"] in ("pass", "site-limited", "refused"):
            local = local_check(a.ytdlp, site["url"])
        results.append({"id": site["id"], "name": site["name"], "url": site["url"], "expected": site["expected"],
                        "verdict": verdict, "http": status, "note": note, "seconds": round(secs, 1),
                        "title": data.get("title"), "hasVideo": data.get("hasVideo"), "local": local})
        print(f"{verdict:8} {site['name']:22} HTTP {status:<3} {secs:5.1f}s  {note}"
              + (f"  | from this PC: {'works' if local['ok'] else local['error']}" if local else ""))

    bad = [r for r in results if r["verdict"] in ("FAIL", "CHANGED", "DOWN")]
    summary = {"baseUrl": base, "checkedAt": time.strftime("%Y-%m-%d %H:%M"), "total": len(results),
               "pass": sum(r["verdict"] == "PASS" for r in results),
               "limited": sum(r["verdict"] == "LIMITED" for r in results), "problems": len(bad), "results": results}
    (out / "web-results.json").write_text(json.dumps(summary, indent=2), encoding="utf-8")

    lines = [f"# Web app check {summary['checkedAt']}", "", f"Server: {base}", "",
             f"**{summary['pass']}/{summary['total']} as expected · {summary['limited']} site-limited · {summary['problems']} problems**", "",
             "| Result | Site | Expected | HTTP | Time | Note | From this PC (desktop route) |", "|---|---|---|---|---|---|---|"]
    for r in results:
        loc = "" if not r["local"] else ("works" if r["local"]["ok"] else r["local"]["error"].replace("|", "/"))
        lines.append(f"| {r['verdict']} | {r['name']} | {r['expected']} | {r['http']} | {r['seconds']}s | {r['note'].replace('|', '/')} | {loc} |")
    lines += ["", "PASS = behaved as expected. LIMITED = site-side limit, report only. FAIL = a must-work site broke on the server.",
              "CHANGED = a refused/gated site behaves differently (update MediaUrl.BlockedSites or the messages). DOWN = server unreachable."]
    (out / "web-results.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    sys.exit(1 if bad else 0)


if __name__ == "__main__":
    main()
