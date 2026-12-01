# Sign the binaries, sign the update manifest

*Research as of 2026-12-01. Not legal advice. The legal sections summarise mostly US case law, taken largely from law-firm commentary.*

**Summary.** The current setup still works, but its weakest point is now update integrity, not installer polish. Onova installs whatever ZIP appears on the GitHub release and checks no signature or hash. Anyone who gets control of the publishing account, or of a `gh` token used by the scheduled release agents, could push malware to every user in one step. The cheapest fix with the biggest effect has two parts. First, sign the update manifest with an offline Ed25519 key and check that signature and the ZIP's SHA256 before applying an update. Second, add Microsoft **Artifact Signing** (about **$9.99/month**) so the EXE, DLLs, installer and uninstaller carry "Thiink Media Graphics" as a verified publisher. Inno Setup 6 is still supported (6.7.4 shipped 2026-10-28), but 7.x is now the main line. Velopack is the actively maintained alternative to Onova if you later want delta updates and a cleaner per-user install. The terms design already matches the stronger legal patterns: installer clickwrap, a re-prompt only when the terms version changes, and a required-update screen that still lets the app run offline. What it lacks is a clear "what changed" summary and dated evidence of each acceptance screen.

## Onova is frozen and blind to tampering; Velopack is the maintained path

Onova is not archived, but it is in Tyrrrz's "maintenance" status: bug fixes only, and the last release was 2.6.13 on 2025-03-28 ([Onova](https://github.com/Tyrrrz/Onova); [project status](https://github.com/Tyrrrz/.github/blob/prime/docs/project-status.md)). Its own README says it targets **portable archive apps, not installers** ([Onova](https://github.com/Tyrrrz/Onova)). A search of its source finds **no hash, signature or verification logic** ([source tree](https://github.com/Tyrrrz/Onova/tree/prime/Onova/Services)). Tyrrrz's own YoutubeDownloader still uses Onova, but it ships ZIPs only and no installer ([UpdateService.cs](https://github.com/Tyrrrz/YoutubeDownloader/blob/prime/YoutubeDownloader/Services/UpdateService.cs)). So putting an Inno installer in front of Onova's update-in-place model is this project's own combination, not an upstream pattern.

The GitHub resolver also calls `api.github.com` without authentication. That API allows **60 requests per hour per IP**, and conditional 304 replies only stop counting against the limit when the request is authenticated ([GitHub rate limits](https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api); [best practices](https://docs.github.com/en/rest/using-the-rest-api/best-practices-for-using-the-rest-api)). Users behind a shared IP (carrier-grade NAT, offices, VPNs) can get 403 or 429 errors on update checks. A required-update gate has to treat those errors as "no update".

Velopack (MIT; 1.2.161 stable on 2026-09-29) installs per user to `%LocalAppData%` with no admin rights. It offers zstd **delta updates**, **SHA256 verification** of downloaded packages, and built-in signing through signtool or Artifact Signing ([Velopack](https://github.com/velopack/velopack); [installer docs](https://docs.velopack.io/packaging/installer); [signing](https://docs.velopack.io/packaging/signing)). Its hashes sit on the same release as the package, though. That guards against corrupted downloads, not against a compromised account. Velopack documents no migration from Inno Setup. The ClickOnce pattern can be adapted: ship one final Onova update that runs the Velopack Setup and then silently uninstalls the Inno copy ([ClickOnce migration](https://docs.velopack.io/migrating/clickonce)). MSIX is a poor fit here. It needs a trusted certificate, the `ms-appinstaller:` protocol has been **disabled by default since December 2023**, and GitHub hosting needs a hand-maintained `.appinstaller` file ([Microsoft Learn](https://learn.microsoft.com/en-us/windows/msix/app-installer/app-installer-file-overview)).

The Notepad++ attack shows why HTTPS alone is not enough. From about June 2025, attackers hijacked its update traffic. The fix needed two layers: certificate-pinned checks of the downloaded installer (CVE-2025-15556, v8.8.9) and a **signed update manifest** (v8.9.2, February 2026) ([Notepad++](https://notepad-plus-plus.org/news/v889-released); [The Register](https://www.theregister.com/2026/02/18/notepadplusplus_security_update/)). The old updater compared hashes against an XML file served from the same place as the installer, which gave no proof of authenticity ([Advanced Installer](https://www.advancedinstaller.com/the-notepad-plus-plus-attack-explained.html)). A `SHA256SUMS` file uploaded next to the ZIP would repeat that mistake.

## EV no longer buys SmartScreen trust; Artifact Signing is the cheap default

Microsoft now says plainly that **"EV certificates no longer bypass SmartScreen"**. Signed and unsigned apps alike build reputation from install volume. The difference is that **unsigned files start from zero with every release**, while a consistent signing identity carries reputation forward. Smart App Control on Windows 11 blocks unsigned executables that have no reputation, and that includes the app EXE after an auto-update ([MS Learn: SmartScreen](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation)). The rule since 1 March 2026 caps certificate lifetime at **460 days**, so any CA certificate now has to be renewed about once a year ([CA/B Forum CSC-31](https://cabforum.org/2025/11/17/ballot-csc-31-maximum-validity-reduction)).

Artifact Signing (formerly Trusted Signing) is Microsoft's recommended service: **$9.99/month for 5,000 signatures**, no hardware token, and integration with GitHub Actions ([SKU](https://learn.microsoft.com/en-us/azure/artifact-signing/how-to-change-sku)). Organisations in the US and 11 other regions can apply, and individuals only in the US and Canada. The certificate shows the validated legal name, and validation takes 1 to 30 business days with a government-ID check ([Quickstart](https://learn.microsoft.com/en-us/azure/artifact-signing/quickstart)). It needs a paid Azure subscription and will not issue EV ([FAQ](https://learn.microsoft.com/en-us/azure/artifact-signing/faq)). Inno's `SignTool` directive can call it and also signs the uninstaller ([Inno SignedUninstaller](https://jrsoftware.org/ishelp/topic_setup_signeduninstaller.htm)). One July 2025 forum report describes signing failing inside ISCC while the same command worked when run by hand ([forum](https://groups.google.com/g/innosetup/c/IWZUnJ0MHuw)).

Microsoft's advice is to **sign all files, sign every release, and never modify a file after signing it** ([MS Learn](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation)). In practice the order is: publish, sign the EXE and your own DLLs, zip the signed folder, then compile and sign the installer.

## Recommendation table

| Option | Pros | Cons | Cost |
|---|---|---|---|
| **Keep Inno 6 + Onova, add an offline-signed manifest** (Ed25519 key, public key embedded in the app, check signature then ZIP SHA256 before applying) | Smallest change. Blocks a malicious ZIP even if GitHub is compromised. | Custom code. The key must never sit in CI or agent environments. Onova gets no new features. | Free |
| **Artifact Signing** (Basic) | Verified publisher name. Reputation carries across releases. Avoids Smart App Control blocks. Works in CI. | Paid Azure subscription, ID validation, US/CA limit for individuals. Does not remove first-release warnings. | ~$120/yr ([SKU](https://learn.microsoft.com/en-us/azure/artifact-signing/how-to-change-sku)) |
| **OV certificate (SSL.com)** | Any country. Standard tooling. | Yearly reissue (460-day cap). Hardware token or a metered cloud plan; 20 signings/month overflows quickly when signing many DLLs. | $129/yr + $379 token, or eSigner from $180/yr ([SSL.com OV](https://www.ssl.com/products/software-integrity/code-signing/ov/); [eSigner](https://www.ssl.com/guide/esigner-pricing-for-code-signing/)) |
| **EV certificate** | Strongest vetting. | **No SmartScreen benefit any more.** Expensive. | eSigner EV from $900/yr ([eSigner](https://www.ssl.com/guide/esigner-pricing-for-code-signing/)) |
| **SignPath Foundation** | Free for OSS, HSM-backed. | Certificate names "SignPath Foundation", not Thiink. Requires an OSI licence, no proprietary parts, verified CI builds, MFA and an approval workflow ([terms](https://signpath.org/terms)). | Free |
| **Migrate to Velopack** | Maintained. Deltas cut the ~108 MB ZIP. SHA256 checks. Built-in signing. Clean per-user install. | No documented Inno migration; you would need a one-time bridge release. Still needs a signed manifest or Authenticode pinning to prove authenticity. | Free (MIT) |
| **Upgrade to Inno Setup 7.x** | 64-bit installers, long paths, newer signing options. | Some script compatibility breaks ([What's New](https://jrsoftware.org/files/is7-whatsnew.htm)). | Free; commercial use is "requested" to buy a licence ([jrsoftware.org](https://jrsoftware.org/)) |
| **MSIX / App Installer** | OS-managed updates. | Needs a trusted certificate. One-click install disabled by default. Read-only install folder conflicts with bundled ffmpeg/yt-dlp (inference). | Certificate cost |

## Terms, privacy and required updates match the stronger legal patterns

Courts keep enforcing **true clickwrap**: a required "I accept" with the full terms available. Sign-in wrap ("by continuing you agree") has lost more often since *Chabolla v. ClassPass* (9th Cir. 2025), and 2026 rulings turned on how close and how clear the notice was ([Goldman](https://blog.ericgoldman.org/archives/2025/03/the-ninth-circuit-has-a-lot-to-say-about-online-contract-formation-much-of-it-confusing-chabolla-v-classpass.htm); [Proskauer](https://www.proskauer.com/blog/online-contract-formation-turns-on-design-and-context-lessons-from-recent-circuit-court-decisions)). An Inno license page that keeps Next disabled until "accept" is chosen fits that pattern. The research found no installer-specific case, though.

When terms change, "continued use = acceptance" holds only after real notice, and courts are scrutinising email-plus-continued-use workflows more closely ([DWT](https://www.dwt.com/insights/2024/12/binding-former-subscribers-to-terms-of-service); [MoFo](https://www.mofo.com/resources/insights/26011-email-isn-t-enough-courts-take-a-harder-look)). A required re-prompt is stronger. Adobe's 2024 backlash shows that the re-prompt must say **what changed** ([Adobe](https://blog.adobe.com/en/publish/2024/06/06/clarification-adobe-terms-of-use)).

A local-only acceptance record proves little in court. Courts and practitioners lean on proof of the **process**: dated screenshots, version archives, and code showing that acceptance gates installation and use ([Proskauer](https://www.proskauer.com/blog/online-contract-formation-turns-on-design-and-context-lessons-from-recent-circuit-court-decisions); [Law360 via Saul Ewing](https://www.saul.com/sites/default/files/documents/2025-08/Law360%20-%202%20Appellate%20Rulings%20Offer%20Clickwrap%20Enforcement%20Road%20Map.pdf)). A server log would undercut the "no data collected" promise.

CCPA thresholds put a free app well out of scope ([CPPA](https://www.cppa.ca.gov/regulations/cpi_adjustment.html)). The privacy policy should still disclose that update checks and downloads expose the user's IP address to **GitHub** ([GitHub privacy](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement)). No rule bans required updates. Firebase-style practice is a hard block only below a minimum version, a soft prompt otherwise, and **fail open** when the check cannot run ([Firebase](https://firebase.google.com/docs/remote-config/use-cases/minimum-version); [Clerk](https://clerk.com/changelog/2026-11-03-minimum-app-version.md)). Keeping offline use available also matches the EU Digital Content Directive's safe harbour of letting users keep the unmodified version, even though the directive likely does not apply ([Art. 19](https://www.legislation.gov.uk/eudr/2019/770/article/19/adopted)).

**Uninstall hygiene** is thinly covered by the sources. Sign the uninstaller. Say in the privacy policy how to delete local data in `%AppData%\EnhancedYoutubeDownloader`. Keep the installer free of bundled offers to avoid potentially-unwanted-app (PUA) flags ([MS Learn](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation); [SignPath terms](https://signpath.org/terms)).

## Contradicts or risks in the current setup

**Unverified updates.** Onova applies any ZIP whose name matches `EnhancedYoutubeDownloader-*.zip` on the latest release. A stolen `gh` token, including one used by the scheduled agents or by the JrLordMoose/ThiinkMG account switch, is enough to push code to every user. This is the top risk.

**Version drift.** Onova overwrites files in place, but Inno's Add/Remove Programs entry (DisplayVersion) keeps showing the version that was originally installed unless the app updates it. Onova itself warns that it is not built for installed apps.

**Unauthenticated rate limit.** Update checks share the 60/hour per-IP limit. To avoid it, use a static manifest on GitHub Pages or the `releases/latest/download/` URL, and never embed a token in the app.

**Full download every time.** Each update downloads the full ~108 MB ZIP. Velopack's deltas would shrink small fixes.

**Unsigned releases.** Every release resets SmartScreen reputation, and Smart App Control may block the app outright. Paying for EV would not fix this; standard signing would carry reputation forward.

**Aging Inno line.** The project is on Inno 6.x while 7.x is the main line. That is fine for now, but plan the upgrade. If Thiink earns revenue from the app, note the commercial-licence request.

**Thin acceptance evidence.** The only record of acceptance is local. Archive every terms version and dated screenshots of each acceptance screen.

**Gaps.** Velopack's rollback behaviour and any update-time Authenticode check are undocumented. The research did not confirm whether Artifact Signing still has a minimum business-age rule, or whether SignPath accepts downloader apps.

## Conclusion

The real exposure here is a stolen account, not a missing installer feature. Authenticode signing and an offline-signed manifest address different threats: signing builds trust with Windows, and the manifest builds trust with your own updater. Velopack is worth adopting for bandwidth and maintenance reasons, but it does not remove the need for the manifest.

## Sources (accessed 2026-12-01 unless noted)

- Tyrrrz/Onova repo and source, last release 2025-03-28: https://github.com/Tyrrrz/Onova
- Tyrrrz project-status definitions: https://github.com/Tyrrrz/.github/blob/prime/docs/project-status.md
- Tyrrrz YoutubeDownloader UpdateService (v1.17.2, 2026-11-29): https://github.com/Tyrrrz/YoutubeDownloader/blob/prime/YoutubeDownloader/Services/UpdateService.cs
- Velopack repo (1.2.161, 2026-09-29) and docs (undated): https://github.com/velopack/velopack ; https://docs.velopack.io/packaging/signing ; https://docs.velopack.io/migrating/clickonce
- Microsoft Learn, App Installer file overview (updated 2026-11-09): https://learn.microsoft.com/en-us/windows/msix/app-installer/app-installer-file-overview
- Inno Setup 7 What's New (through 7.1.1, 2026-10-28): https://jrsoftware.org/files/is7-whatsnew.htm
- GitHub REST rate limits and best practices: https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api
- Notepad++ v8.8.9 notes (Dec 2025); The Register (2026-02-18); Advanced Installer analysis: https://notepad-plus-plus.org/news/v889-released ; https://www.theregister.com/2026/02/18/notepadplusplus_security_update/ ; https://www.advancedinstaller.com/the-notepad-plus-plus-attack-explained.html
- Microsoft Learn, SmartScreen reputation (2026-05-04): https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation
- Artifact Signing SKU (2026-01-06), Quickstart (2026-05-21), FAQ (2026-11-17): https://learn.microsoft.com/en-us/azure/artifact-signing/how-to-change-sku ; https://learn.microsoft.com/en-us/azure/artifact-signing/quickstart ; https://learn.microsoft.com/en-us/azure/artifact-signing/faq
- CA/B Forum Ballot CSC-31 (2025-11-17): https://cabforum.org/2025/11/17/ballot-csc-31-maximum-validity-reduction
- SSL.com OV pricing; eSigner pricing (2026-03-25): https://www.ssl.com/products/software-integrity/code-signing/ov/ ; https://www.ssl.com/guide/esigner-pricing-for-code-signing/
- SignPath Foundation terms (undated): https://signpath.org/terms
- Inno Setup forum, Artifact Signing in ISCC (Jul 2025): https://groups.google.com/g/innosetup/c/IWZUnJ0MHuw
- Goldman on Chabolla (Mar 2025); Proskauer (Jul 2026); Saul Ewing/Law360 (Aug 2025): https://blog.ericgoldman.org/archives/2025/03/the-ninth-circuit-has-a-lot-to-say-about-online-contract-formation-much-of-it-confusing-chabolla-v-classpass.htm ; https://www.proskauer.com/blog/online-contract-formation-turns-on-design-and-context-lessons-from-recent-circuit-court-decisions ; https://www.saul.com/sites/default/files/documents/2025-08/Law360%20-%202%20Appellate%20Rulings%20Offer%20Clickwrap%20Enforcement%20Road%20Map.pdf
- DWT (Dec 2024); MoFo (Mar 2026): https://www.dwt.com/insights/2024/12/binding-former-subscribers-to-terms-of-service ; https://www.mofo.com/resources/insights/26011-email-isn-t-enough-courts-take-a-harder-look
- Adobe terms clarification (2024-06-06): https://blog.adobe.com/en/publish/2024/06/06/clarification-adobe-terms-of-use
- CPPA CPI adjustment (2025): https://www.cppa.ca.gov/regulations/cpi_adjustment.html
- GitHub General Privacy Statement (effective 2024-02-01): https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement
- EU Directive 2019/770, Art. 19: https://www.legislation.gov.uk/eudr/2019/770/article/19/adopted
- Firebase minimum-version pattern; Clerk changelog (2026-11-03): https://firebase.google.com/docs/remote-config/use-cases/minimum-version ; https://clerk.com/changelog/2026-11-03-minimum-app-version.md
