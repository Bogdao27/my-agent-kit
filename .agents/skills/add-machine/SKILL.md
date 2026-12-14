---
name: add-machine
description: "Register a new machine or update a computer name while preserving case assignments."
disable-model-invocation: true
---

1. **Resolve the current machine.** Check `$env:COMPUTERNAME` against the [registry](../../../config/machines.json) and verify its profile under [machines.md](../../../docs/agents/machines.md). If resolution fails, explain why and limit work to reading and discussion. Propose a [separate kit PR](../../../docs/agents/machines.md#adding-or-renaming-a-machine) from a known machine.

2. **Identify the target.** Follow the current machine's profile and the [kit workflow](../../../docs/agents/implementation.md) for this PR. Use the user's information about the target machine. Ask about any gaps or conflicts before making changes.
   - **New machine.** Establish a stable key, the Windows computer name, available tools and restrictions, the tracker ([GitHub Issues](../../../docs/agents/issue-tracker-github.md) or [local Markdown](../../../docs/agents/issue-tracker-local.md)) and who pushes, opens and merges PRs and checks CI.
   - **Rename.** Identify one existing entry by key or old computer name and get the new computer name. A repeated registration never implies a rename.

3. **Check for collisions before writing.** Compare the proposed computer name with all registered names, ignoring case. Exclude only the entry being renamed. For a new machine, also check that the key is unused and the proposed profile path under [machines/](../../../docs/agents/machines/) is free in the registry and on disk. On any collision, report it and leave all files untouched.

4. **Apply only the requested change.** For a new machine, add one registry entry and create its profile headed `# <key>` with the target's tools, restrictions, PR workflow and a relative link to the selected tracker guide. For a rename, change only `computer_name` in the identified entry. Verify the diff preserves every case assignment and run [Test-Kit](../../../docs/agents/validation.md). Report the key, change and check result.
