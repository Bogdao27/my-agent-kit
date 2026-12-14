---
name: add-case
description: "Create a case on the current machine and connect it to its tracker."
disable-model-invocation: true
---

1. **Identify the machine.** Follow [machines.md](../../../docs/agents/machines.md) to resolve the current key, profile and [tracker](../../../docs/agents/machines.md#trackers-and-shared-kit). Read the profile's tracker guide. Keep application code for a separate request.

2. **Check the name before writing.** Use the supplied name or ask for one. It must be a single English directory name valid on Windows, such as `inventory-manager`. Reject paths, dot segments, reserved device names, trailing dots or spaces and names [excluded from validation](../../../scripts/kit/Files.ps1). Check that `cases/` is a real directory if present and that no entry matches the name ignoring case, including files, hidden entries and links. On an invalid name or collision, stop without changes and ask for another name.

3. **Clarify the case.** Ask for any missing purpose and constraints, including tools, data restrictions and verification. Use [writing-for-agents](../writing-for-agents/SKILL.md) for the instructions. Run the initial [required checks](../../../docs/agents/implementation.md#checks) before creating files.

4. **Create `cases/<case>/` exclusively.** If creation fails or the directory already exists, stop without writing into it. Create only the following inside the new directory.
   - Follow the [new case rules](../../../docs/agents/machines.md#cases) for `case.json` and `GLOSSARY.md`. Verify the stored key matches the current machine. Define only established case terms.
   - Write `AGENTS.md` with the purpose, case-specific constraints and a `## Verification` section. Include agreed checks or state that no case-specific checks exist yet.
   - Write `CLAUDE.md` with `@AGENTS.md` on its own line.
   - Create `docs/agents/` and `docs/adr/` with an empty `.gitkeep` in each so both survive checkout.

5. **Verify and connect.** Run [kit validation](../../../docs/agents/validation.md) and check the new directory contents. Once they pass, follow the selected tracker guide. In a dry run, simulate tracker writes.
   - On GitHub verify the repository, create the case label only if missing and confirm it is active (`gh api` returns the label with `"archived_at": null`). If archived or unverifiable, leave it unchanged and report tracker setup as unfinished.
   - Local tracking needs no files until the first spec or ticket.

   Report the case path, machine key, tracker, check results and any unfinished setup.
