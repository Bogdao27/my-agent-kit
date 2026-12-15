---
name: rollback
description: "Restore a case program from a chosen backup after checking data compatibility."
disable-model-invocation: true
---

1. **Identify the case and installation.** Resolve the [machine](../../../docs/agents/machines.md) and follow its profile. Read `cases/<case>/AGENTS.md` and check the [case assignment](../../../docs/agents/machines.md#cases) before proceeding. Respect access limits even for inspection. Where the case reserves a step for the user, ask them to perform it and wait for the result. Leave automatic recovery after a failed installation to the installer.

2. **Offer a choice.** Read the version of the installed program and list available program backups by version and date or identifier. Show the current version and ask which backup to use if the request leaves a choice. If the installed version is unknown or no suitable backup exists, explain the blocker and stop without changes.

3. **Check compatibility before changes.** Identify user data, including files stored beside the program. Verify the version in the selected backup. Confirm that version can use the current data safely. Use documented format support or test isolated copies. If either check fails or remains uncertain, report the evidence and stop. Repeat these checks if the target or data changes.

4. **Agree on the rollback.** Show the installation, current and target versions, backup, compatibility evidence and risks. Wait for explicit approval of this rollback. On refusal, leave everything unchanged.

5. **Restore and verify.** Follow the case's restore procedure for the approved program files only. Preserve user data throughout restoration and verification. If the procedure could overwrite user data, stop before running it. Restoring user data requires separate permission for a specific data backup after explaining which changes would be lost.

   Check the resulting version against the target, run the case's functional checks and verify data preservation. Report the actual version, check results, data status and unresolved problems, including any partial restoration or checks you could not run.
