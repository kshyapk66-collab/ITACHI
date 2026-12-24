# Verified Workflow Delivery

## Verify every node and tool before delivery

- Read the node definitions from the installed code or the official node source and use the exact class name for each node in the delivered file.

- Treat a display title as a label only and never copy it into a file as a node type.

- Load or validate the delivered file against the real node registry before you hand it over and fix every unknown node first.

- Check that each tool you plan to prescribe is installed on the target machine before you prescribe it and offer a fallback only when the check fails.

- Treat a missing import, a missing node and a failed start as a delivery failure and do not hand over a file that still needs the user to guess the fix.

## Verify a generated config inside the built file

- Read the startup log line that names the failure before you name a root cause and quote the exact line in your diagnosis.

- Open the generated config file from the built artifact itself and read its actual bytes and check for a placeholder value, an empty value, a broken line, or a syntax error before you claim the file is packed correctly.

- Keep one running list of causes you have already tested and ruled out and do not announce a ruled out cause again as the new fix.

- Hand over a build as fixed only after a fresh run of that same build shows the same log line gone and state which log line you checked.

- Label the build unverified when you have not seen a fresh log from the new build and do not present a code change alone as proof the failure is gone.

- Treat a build system report of success as not proof the app opens and do not hand over an executable on that report alone.

- Run a smoke check that starts the built file or imports its main module and confirm it stays open without an import or syntax error before you call it ready.

- Add that smoke check to the build pipeline so a broken import or a missing packed file fails the build instead of shipping in a successful build.

- Render the changed screen at the target window size and check for overlapping text and clipped controls before you claim a layout fix.

- Check the installer artifact itself exists and has the expected size after the build and do not report an installer ready when only the plain executable was built.

- Label the delivery unverified and name the exact check you could not run when the target operating system is not available to you.

## Find every file by its full exact name

- Search the web with the full exact filename and the full exact model or node name and do not shorten either name in the search.

- Record the source, the exact filename and the exact destination folder for each required file before you tell the user to download it.

- Confirm that a search result actually names the required file and do not claim a file is unavailable only because a partial search found nothing.

- Treat an icon or a link in an issues panel as unproven until you confirm what it does and do not claim it downloads a file when it only copies a name.

- Ask for files one at a time when the folders differ and confirm each destination folder exists before moving to the next file.

## Deliver one complete ready file

- Deliver a single complete file that the user can load and run with only the normal selections the file itself requires, such as choosing an input video or photo.

- Stop sending incremental patches once the user asks for a complete ready file and rebuild the file as a whole instead.

- List every file that is still missing and every step that is still untested in the handover and label the delivery as incomplete while any item remains.

- State plainly when a generation or a run is still unverified and do not present a loaded workflow as a successful run.

## Keep local control local

- Keep control of a program running on the users own machine in a local interface or in the program itself and do not offer a hosted page as the way to reach it.

- Remember that a hosted page cannot reach a private local address and that a green status on the local machine does not prove a hosted page can reach it.

- Explain the local only limit in plain words before you build a hosted workaround and offer the direct local route first.

## Present the result simply

- Present the working result as a direct visible control or a direct simple view when the user asks for a simple view and do not require the user to read a node graph.

- Give exact filenames, exact folder names and one check after each step and wait for the users verdict on that step before calling the work done.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Offer a small local launcher or a simple local interface when the underlying graph is too complex for the user to operate directly.

- Split a long download list into a short ready to run test first so one small file can prove the setup before the large files are downloaded.

- Reuse a verified complete file for the next similar delivery instead of rebuilding the same graph from display titles again.
