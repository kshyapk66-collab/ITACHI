# Deliver a Windows Batch Launcher That Stays Visible

## Check every placeholder before you ship

- Search every launcher file and every env file for each placeholder before you ship the folder.

- Compare the placeholder text in the launcher check with the placeholder text in the env file and fix any mismatch before delivery.

- Reject any delivery that still contains a placeholder value and name the file that holds it.

## Keep the error visible when the launcher fails

- Write each launcher error to a log file in the delivered folder before the launcher exits.

- Pause the launcher window after an error so the user can read the message instead of watching the window close.

- Show the log file path in the same reply as the delivery so the user can find the error without hunting for it.

## Check the credential before any login call

- Check the credential format before any login call and stop when the format is wrong.

- Stop with a plain reset instruction when the credential is wrong and do not try the login call first.

## Bundle external tools with the app

- Ship each external command line tool the app needs in the app folder beside the launcher and call it from that folder first so a missing system PATH does not stop the app.

- Check the health line or startup log for the bundled tool before you call the delivery done and fix a missing tool before you hand the app over.

- When the launcher must download a tool, try curl first and then PowerShell with TLS 1.2 enabled and check the downloaded file size against the expected size before you use it.

- Tell the user to open a new command window and restart the app after installing a tool because a running app keeps the old PATH and still reports the tool missing.

- Tell the user not to double click a command line tool on its own and to move it into the app folder with Cut and Paste when a manual download is needed.

## State what you tested and how long the app stays online

- State plainly when you checked the launcher only on Linux and have not run it on Windows.

- Tell the user the app stays online only while its launcher window stays open.

- Ask the user for the result of a Windows run before you call the delivery done.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer to recheck the launcher after the user runs it on Windows so the next version carries a Windows tested result.
