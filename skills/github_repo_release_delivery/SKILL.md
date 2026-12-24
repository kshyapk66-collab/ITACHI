# GitHub Repo and Release Delivery

## Plan visibility and approvals first

- Confirm the exact owner, repository name, visibility and release artifact before you create anything.

- Explain in one short message which steps need approval and why, then trigger each approval once. Stop after a denial and do not resend the same share or approval request.

- Warn before creating a private repository that Actions builds can fail on account billing or spending limits. Ask the user to choose private with that risk or public before you build.

- Never make a repository public without explicit approval for that repository. Scan the files to push for keys, tokens, passwords and private user assets first, and keep anything private out of the push.

## Create the repository by the route that works

- Try the GitHub connector once for repository creation when it offers that operation.

- Treat a 403 response saying the resource is not accessible by the integration as a connector limit, not as the user refusing permission. Do not retry the same call in a loop and do not ask the user to allow it again.

- Switch to `browser.browse` on GitHub and create an empty repository with no README, licence or gitignore so the first code push has no conflict. Carry the exact owner, name and approved visibility into the browser task.

- Verify the created repository page shows the right owner, name and visibility badge before you push. Complete any sudo or email code step only with the user's approval and never paste a code into chat.

## Push code, then the workflow

- Push the application code through the connector after the empty repository exists, and read back the pushed commit so you know the exact commit that landed.

- Expect the connector to be unable to push files under `.github/workflows`. Add the workflow file through the GitHub web editor in `browser.browse` instead of retrying the connector push.

- Keep the version string in the code, the workflow trigger and the release tag in agreement before you start a build.

- Sequence the steps so the code push is approved and verified before the release build starts. A build that starts before its code push lands produces a stale artifact.

## Verify the release before announcing it

- Check the Actions run result and confirm the run built the intended commit. Name the commit and version you verified.

- Read a fast private repository build failure for a billing or spending limit message before you debug the code. Offer the public repository route only as the user's choice, with the secret scan repeated first.

- Confirm the release page lists the expected artifact name and a plausible size before you send a download link.

- Tell the user plainly when a release was built from an older commit and must not be downloaded, then rebuild from the verified commit.

- State what is still untested, such as a first run on the user's Windows PC or a SmartScreen warning on an unsigned executable. A green Actions build is not a Windows run test.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Websites

- [GitHub](https://github.com/) for creating the empty repository, adding the workflow file in the web editor and checking Actions runs and releases. Carry the exact owner, repository name, approved visibility and workflow file content into `browser.browse`, and verify the visibility badge, the run commit and the release artifact there.

## Alternatives for better results

- Deliver a local zip first when the user only needs the app and has not asked for a repository or an Actions build.

- Reuse an existing repository the connector can already reach when the user approves it, instead of creating a new one.
