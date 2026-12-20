# 🍪 Sign-in with a cookies.txt file

**Most people never need this.** Enhanced YouTube Downloader works without signing in for most YouTube and TikTok videos, X/Twitter, Facebook, Dailymotion, Twitch, SoundCloud and direct video links. Set up a cookies file only if the app tells you a site needs you to sign in.

---

## When do I need it?

You need it when a download fails with **"Sign-in required"** (the app also asks you automatically), for example:

| Situation | Why |
|---|---|
| YouTube says **"Sign in to confirm you're not a bot"** | YouTube is suspicious of your network (VPN, shared/office Wi-Fi, lots of downloads). This often comes and goes. |
| **Private** or members-only videos | Only a signed-in account with access can watch them. |
| **Instagram**, **Reddit**, **Vimeo** | These sites now require an account for most videos. |
| Posts marked **sensitive, mature or age-restricted** on any site | Sites such as TikTok (*"may not be comfortable for some audiences"*), YouTube (age-restricted), Instagram, X, Facebook and Reddit (NSFW) only show them to signed-in adults. Export the cookies while signed in to that site. (The web app can't open these: it never uses your sign-in.) |

## What is a cookies.txt file?

When you sign in to a website, your browser stores small "cookies" that prove you're signed in. A **cookies.txt** file is a copy of those cookies for one website. The app hands it to the downloader so the download looks like it comes from you, signed in.

- ✅ It stays **on your computer**. The app never uploads it, copies it or reads it beyond passing it to the downloader.
- ⚠️ **Treat it like a password.** Anyone with the file can use that session of your account. Don't share it, email it or put it in a cloud folder others can see. A **secondary account** is a good idea.

## Why not just "Use Browser Cookies"?

On Windows, **Chrome, Edge, Brave, Opera and other Chromium browsers encrypt their cookies** so other apps can't read them. Selecting them fails with *"Couldn't Read Browser Cookies"*. **Firefox** is the only browser whose cookies the app can read directly. A cookies.txt file works with **any** browser, so we recommend it.

## Set it up (about 3 minutes)

You need a computer for this (Windows, Mac or Linux). Phones and tablets can't export cookies, and the [web app](https://enhanced-youtube-downloader-web.onrender.com/) never uses your sign-in, so sign-in downloads need the desktop app.

> **About the extension:** we recommend **Get cookies.txt LOCALLY**, a free, open-source browser extension made by an independent developer. **We are not affiliated with, endorsed by, or sponsored by it or its developer.** We suggest it because it saves the file only on your computer (it doesn't upload anything) and its code is public. Install and use it at your own choice, under its own terms. See our [Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5) (section 4).
>
> ⚠️ **Check the exact name.** An older, different extension called just "Get cookies.txt" (without **LOCALLY**) was removed from the Chrome Web Store after reports that it sent cookies to a remote server. Install only the one linked below.

### Step 1: Install the extension

| Your browser | Install link |
|---|---|
| **Chrome, Brave, Edge, Opera, Vivaldi** (Chromium browsers) | [Get cookies.txt LOCALLY on the Chrome Web Store](https://chromewebstore.google.com/detail/get-cookiestxt-locally/cclelndahbckbenkjhflpdbgdldlbecc) |
| **Firefox** | [Get cookies.txt LOCALLY on Firefox Add-ons](https://addons.mozilla.org/firefox/addon/get-cookies-txt-locally/) |

1. Open the link for your browser.
2. Click **Add to Chrome** (or **Add to Brave**, **Get** in Edge, **Add to Firefox**), then **Add extension** in the pop-up.
   - **Edge:** if it asks, click **Allow extensions from other stores** first, then **Add to Chrome** → **Add extension**.
3. You'll see a short confirmation. The extension is now installed, but it's hidden behind the puzzle-piece menu.

### Step 2: Pin it to your toolbar (recommended)

Pinning keeps the extension one click away, so you don't have to dig through menus each time.

| Browser | How to pin |
|---|---|
| **Chrome / Brave / Opera / Vivaldi** | Click the **puzzle piece** 🧩 at the top right → find **Get cookies.txt LOCALLY** → click the **pin** 📌 next to it. |
| **Edge** | Click the **Extensions** icon (puzzle piece) → click the **eye** 👁 icon (**Show in toolbar**) next to it. |
| **Firefox** | Click the **puzzle piece** 🧩 → click the **gear** ⚙ next to the extension → **Pin to Toolbar**. |

Its icon now sits next to the address bar.

### Step 3: Allow it in private windows (recommended)

A file exported from a private window keeps working much longer, because your everyday browsing doesn't keep changing that session.

- **Chrome / Brave / Edge:** open `chrome://extensions` (Brave: `brave://extensions`, Edge: `edge://extensions`) → **Get cookies.txt LOCALLY** → **Details** → turn on **Allow in Incognito** (Edge: **Allow in InPrivate**, Brave: **Allow in Private**).
- **Firefox:** `about:addons` → **Get cookies.txt LOCALLY** → **Run in Private Windows** → **Allow**.

You can skip this step: exporting from a normal window works too, it just goes stale sooner.

### Step 4: Sign in to the site

1. Open a private window (**Ctrl+Shift+N** in Chrome/Brave/Edge, **Ctrl+Shift+P** in Firefox; on a Mac use **Cmd** instead of Ctrl).
2. Go to the site you need (for example **tiktok.com**, **youtube.com** or **instagram.com**) and **sign in**.
3. Open the video you want once, to check it plays while you're signed in. If it doesn't play in your browser, it won't download either.

### Step 5: Export the cookies for that site

Stay on that site's tab and click the **Get cookies.txt LOCALLY** icon in your toolbar. A window like this opens:

![Get cookies.txt LOCALLY window with the Export button highlighted](docs/images/cookies-extension-export.png)

Click **Export** (highlighted in red above). That's the only button you need.

| Button | What it does | Use it? |
|---|---|---|
| **Export** | Saves the cookies for **this site only** as a cookies.txt file | ✅ **Yes** |
| **Export As** | Same, but lets you pick the file name and folder | Optional |
| **Copy** | Copies the cookies to your clipboard | ❌ No: anything you paste them into could see your sign-in |
| **Export All Cookies** | Saves the cookies for **every site** you're signed in to | ❌ **No**: that's a copy of all your logins in one file |

Leave **Export Format** on **Netscape** (the default): that's the format the app reads. The table only lists the cookie names and dates so you can see it's the right site; you don't need to read or change anything in it.

The file goes to your **Downloads** folder with a name like `www.youtube.com_cookies.txt` (the site's address + `_cookies.txt`).

### Step 6: Move the file somewhere private and close the window

1. Move the file out of Downloads to a private folder, for example **Documents**, and give it a simple name such as `youtube-cookies.txt`.
2. **Close the private window without signing out.** Signing out cancels the session, and the file stops working.

### Step 7: Use it in Enhanced YouTube Downloader

1. Open the app → **Settings** (gear) → **Advanced** → **Authentication** → **Cookies File** → **Browse**.
2. Pick your file and click **Save**.
3. Go back to the failed download and click **Restart**.

Easier: when a download fails with **"Sign-in required"**, the app asks on its own. Click **Choose cookies.txt** in that message and pick the file.

### Good to know

- **One site per file.** A file exported on one site only signs you in to that site. The app uses one cookies file at a time, so switch files in Settings when you need a different site.
- **Use a secondary account if you can,** especially for sites that dislike downloads. Anything done with the file counts as your account.
- **It expires.** Sessions end after a while (often weeks). When "Sign-in required" comes back, repeat steps 4 to 7 to export a fresh file.
- **Keep it private.** Never email it, post it, put it in a shared or cloud folder, or paste it into a website or chat, including support requests. We'll never ask you for it.
- **Done with it?** Delete the file, click **Clear** in Settings, and sign out of that private session. You can also remove the extension from `chrome://extensions` (or `about:addons`) if you don't need it anymore.
- **The eyd command line uses the same setting.** If you use the [Claude Code plugin](guides/claude-code.md), it signs in with the file chosen here. It only ever reports *that* a cookies file was used, never its path or contents.
- **Only for content your account can already see.** The cookies don't unlock anything extra: they let the app download what you can already watch while signed in.

## It stopped working

| Symptom | Fix |
|---|---|
| "Sign in to confirm you're not a bot" again | The cookies **went stale**: YouTube rotated your session. Export a fresh file (steps 3–6). Exporting from a **private window** makes the file last much longer, because your normal browsing no longer rotates it. |
| "Couldn't Read Browser Cookies" | You turned on **Use Browser Cookies** with Chrome/Edge/Brave. Turn it off and use a cookies file (or Firefox). |
| Still failing with a fresh file | Make sure you were signed in when you exported, that you clicked **Export** (not Copy) on the right site, and that the video plays in your browser while signed in. |
| The extension's window says it can't read cookies | You opened it on a blank page or the browser's settings page. Open the site itself (e.g. youtube.com or instagram.com), then click the extension icon. |
| I can't find the extension icon | It isn't pinned yet: see Step 2. |

## Remove it

**Settings → Advanced → Authentication → Clear**, then delete the cookies.txt file. Signing out of that session in your browser also invalidates the file.

---

*Questions or problems? Use the [Bug Report & Suggestion Form](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) or [open an issue](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/issues). Want to hear about new versions? [Sign up for update emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform). More guides: [Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2) · [Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5) · [Privacy Policy](https://whimsical-shock-d5d.notion.site/Privacy-Policy-429eeb9638a08158873bd917e45e91f9).*
