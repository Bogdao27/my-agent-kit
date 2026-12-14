---
name: wizard
description: "Generate a Windows PowerShell wizard that walks you through the steps only you can perform."
disable-model-invocation: true
---

# Wizard

## 1. Separate automation from human work

Identify the target and required outcomes from the request and relevant documentation, example configuration and workflows. Inspect secret names only. Show who will do each step and confirm the plan with the user.

Run the authorised steps available to you under the machine profile and verify each result. Report failures. Keep only steps that need the user's account, hands or judgement in the wizard, such as signing in or approving a transition.

## 2. Author the human stages

Copy [template.ps1](template.ps1) into a new directory under `$env:TEMP`. Commit a repeatable wizard only on request. Keep the library above `STAGES` intact. Use Windows PowerShell 5.1 alone and save scripts containing Cyrillic as UTF-8 with BOM.

Replace the example with one procedure for a fixed, verified target. Put the non-secret target identifier in the script and title. Use absolute paths and explicit service URLs. Never infer the project from the launch directory or the active account. Ask the user to verify the account and destination before making changes.

Give each stage a descriptive `Name` and two script blocks.

- `Body` walks the user through one action in their language. Use `Open-Url` for a verified public address, `Write-Action` for the click path and `Wait-Human` to pause. **Have the user enter secrets directly at the intended destination.** Keep them out of the wizard, URLs, arguments, chat and reports.
- `Check` returns a single Boolean. Prefer a read-only check of the outcome, such as the existence of a file. Where only the user can see the result, ask about a specific observable change with `Confirm-Action`.

An interruption can repeat an unfinished stage even after its action succeeded. Check for an existing result before repeating the action. Require confirmation before an irreversible step and stop if its previous outcome is uncertain.

## 3. Verify and hand off

Parse the generated script with `[System.Management.Automation.Language.Parser]::ParseFile` and resolve all errors. Trace each stage through success, failure and retry. For a dry run, replace external actions with harmless examples in a temporary copy. Redirected input alone only suppresses browser opening through `Open-Url`.

Give the user the command `powershell.exe -NoProfile -ExecutionPolicy Bypass -File "<path>"`. The same script at the same path resumes after Ctrl+C. The progress file in the user's temporary directory counts passed checks and is removed on success. Editing or moving the script starts fresh, as does `-Restart`. Keep the script available until the user finishes, then remove the temporary copy.
