# Safe GitHub Actions Cleanup

## Separate workflow files from run history

- State which of the two the user asked to clean before you act.

- Explain that deleting a workflow file stops new runs but does not erase old run history.

- Show the live list of workflow files and run history before you claim either one is cleaned.

- Name the exact count you checked in each list when you report the result.

## Protect the runs that must stay

- Write a keep list with the run name and run id for every run the user wants to keep before you delete any run.

- Check each run against the keep list before you delete it and skip every run on the keep list.

- Save or download the artifact of a protected run to local disk and verify its size and hash before you touch its run record.

- Stop the cleanup and ask the user when a run on the keep list cannot be told apart from the runs to delete.

## Delete in small checked batches

- Delete runs in small batches and read the list again after each batch.

- Stop at once when a deleted run was not on the delete list.

- Report the runs that remain and the runs you deleted by name and id after each batch.

- Leave the remaining runs untouched when the session signs out and resume only after sign in.

## Report what is left

- State the workflow files that remain and the run history that remains as two separate counts.

- Name every protected run that still exists after the cleanup.

- State plainly when run history cannot be bulk deleted and what one by one deletion would take.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer to keep the newest run in each repo when the user asks to keep only the latest.

- Offer to download protected artifacts first when a run record is the only copy.
