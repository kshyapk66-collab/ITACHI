# Code signing policy

ONE EYE GOD is open source (MIT, see [LICENSE](LICENSE) and [NOTICE.md](NOTICE.md)).
Releases are built by GitHub Actions from this repository on GitHub-hosted runners
(`.github/workflows/build.yml`), and `scripts/package.ps1` makes the one-click setup.

## Why signing matters

An unsigned program is unknown to Windows forever: every new build can trigger
SmartScreen ("Windows protected your PC") and Defender is quicker to flag it,
because ONE EYE GOD legitimately does things malware also does (clicks and types
in other apps, runs commands the owner asks for, uses the webcam on request).
A real Authenticode signature ties every release to one publisher identity, so
reputation builds up across versions instead of starting from zero each time.
There is no honest shortcut around this: no setting, manifest or trick makes an
unsigned program trusted, and this project will not try to fool antivirus tools.

## The free route: SignPath Foundation

[SignPath Foundation](https://about.signpath.io/product/open-source) signs
open-source projects for free. The certificate belongs to SignPath Foundation,
so Windows shows **SignPath Foundation** as the publisher. It signs only builds
made by this repository's GitHub Actions workflow, and a named approver approves
every release by hand.

What the owner does once:

1. Turn on two-factor authentication on the GitHub account (SignPath requires it).
2. Apply at <https://signpath.org/apply> with: project name **ONE EYE GOD**,
   repository `https://github.com/kshyapk66-collab/ONE EYE GOD`, licence **MIT**,
   and this page as the code signing policy. Mention that releases are built by
   `.github/workflows/build.yml` on GitHub-hosted runners.
3. Install the SignPath GitHub App for the repository when asked.
4. In SignPath, create the project, add the GitHub.com trusted build system,
   an artifact configuration for the setup exe, and a signing policy bound to
   the Foundation certificate. Create a CI user API token with the submitter role.
5. In the GitHub repository (Settings → Secrets and variables → Actions) add:
   - secret `SIGNPATH_API_TOKEN` (the CI token — never commit it to the repo)
   - variables `SIGNPATH_ORG_ID`, `SIGNPATH_PROJECT_SLUG`,
     `SIGNPATH_POLICY_SLUG`, `SIGNPATH_ARTIFACT_SLUG`
6. Add this exact line to the README once approved:
   "Free code signing provided by SignPath.io, certificate by SignPath Foundation"

The workflow already contains the signing step; it stays skipped until
`SIGNPATH_ORG_ID` is set, so builds keep working unsigned meanwhile.

## Signing with your own certificate

If the owner ever buys a certificate instead, `scripts/package.ps1` signs every
program exe, the uninstaller and the setup (SHA256, with a timestamp so the
signature stays valid after the certificate expires) when one of these is set:

```powershell
$env:ONE_EYE_GOD_SIGN_PFX = 'C:\path\cert.pfx'
$env:ONE_EYE_GOD_SIGN_PASSWORD = '...'   # environment only, never in the repo
# or, for a certificate already in the Windows certificate store:
$env:ONE_EYE_GOD_SIGN_THUMBPRINT = '<thumbprint>'
.\scripts\package.ps1
```

With nothing set, the build still succeeds and prints plainly that it is unsigned.

Notes on the paid options, checked December 2026: Microsoft's Azure Artifact
Signing (formerly Trusted Signing) is about $9.99/month, but publicly trusted
certificates are limited to organisations in a short list of countries and
individuals in the US/Canada, so it is not currently a route from India.
EV certificates no longer skip SmartScreen (Microsoft removed that in 2024), so
paying EV prices only for SmartScreen is not worth it. Sigstore/cosign signatures
are not Authenticode signatures and Windows does not use them for SmartScreen.

## If Defender still flags a build (false positive)

Submit the file to Microsoft for analysis and choose "I believe this file should
not be detected": <https://www.microsoft.com/en-us/wdsi/filesubmission>
A signed build with a clean record is normally cleared and stays cleared.
Until signing is in place, SmartScreen's first-run prompt is expected:
choose **More info**, then **Run anyway** — only for a setup downloaded from
this repository's own builds.
