---
name: wizard
description: "Generate a Windows PowerShell wizard that walks you through the steps only you can perform."
disable-model-invocation: true
---

# Wizard

A **wizard** is a Windows PowerShell 5.1 script that walks the user, stage by stage, through the part of a procedure only a human can do: signing in to a third-party dashboard, creating a credential, confirming a one-off migration or cutover. It opens each URL, says exactly what to click and copy, captures the values, writes them where they belong (`.env`, GitHub secrets), checks every stage's result and shows how many stages remain.

[template.ps1](template.ps1) already holds the UX: stage progress, a **check** after every stage, retry on a failed check, hidden secret entry, atomic `.env` upserts, `gh secret` and `gh variable` writes with a manual fallback, resume after an interruption and a closing summary. It needs no modules beyond Windows PowerShell 5.1. **Your job is to scope the procedure, do the automatable part yourself and author only the human stages.** Leave the library above the `STAGES` marker as it is.

A wizard is ephemeral by default: create it in a new folder under `$env:TEMP` and delete it when the job is done. Commit it only when the user wants a repeatable setup path in the repository.

## Process

### 1. Scope the procedure

Read the repository before asking:

- For setup: `.env`, `.env.example`, `README`, framework config and `.github/workflows/*`, where every `secrets.*` and `vars.*` reference is a value the procedure must produce.
- For a migration or transition: the current state, the target state and the irreversible actions between them.

Give every step an owner. An **agent step** is one you can do with your own tools within the request's scope and the machine profile: commands, files, APIs. A **human step** needs the user's account, hands or judgement. Show the user the agent steps you will run and the ordered human stages with the values each produces, and confirm.

**Done when:** every step has an owner, and for each captured value you know (a) where the user gets it, (b) where it is written (`.env`, a GitHub secret, both or nowhere) and (c) whether it is secret.

### 2. Run the agent steps

Run the confirmed agent steps yourself and check each result. Report a step that fails instead of moving it into the wizard silently.

**Done when:** every agent step has run and its result is checked, or its failure is reported.

### 3. Map each human stage

For each stage, write the path a stranger could follow: the URL, what to do there, where the value appears and which variable it fills, e.g. "Dashboard → Developers → API keys → Reveal test key → copy". Where you don't know the current UI or command, check the docs or ask the user: write only steps you can confirm.

Give each stage a **check** of its result. Prefer an automatic one: a value's format, a file, `gh secret list`, a service's response. Use a question about what the user sees only when nothing can be checked automatically.

**Done when:** every stage has concrete instructions and a check.

### 4. Author the wizard

Copy `template.ps1` to the target path and replace the example stages: one entry per human stage, in dependency order, each with a unique `Name`, a `Body` and a `Check`. Use the library helpers: `Write-Instruction`, `Write-Action`, `Write-Note`, `Open-Url`, `Read-Value`, `Read-Secret`, `Set-EnvValue`, `Set-RepoSecret`, `Set-RepoVariable`, `Wait-Human` and `Confirm-Action`.

Hold the bar the template sets:

- Open the URL before asking for its value. Keep a stage to one focused task, since each stage clears the screen.
- A rerun after an interruption repeats the unfinished stage, so make every `Body` safe to repeat.
- Use `Confirm-Action` before any irreversible action.
- **Secrets** reach the script only as the user's input at run time, through `Read-Secret`. Keep secret values out of the script, its arguments, reports and chat. Set a GitHub secret only for values CI actually needs. Before a stage writes `.env`, confirm that Git ignores it.
- Save the script as UTF-8 with BOM when it contains Cyrillic.

### 5. Verify and hand off

- Parse the script and expect no errors:

  ```powershell
  $errors = $null
  [void][System.Management.Automation.Language.Parser]::ParseFile($path, [ref]$null, [ref]$errors)
  $errors
  ```

- Leave the end-to-end run to the user: it opens browsers and waits for human input. Trace it statically instead: every value from step 1 is captured and lands where step 1 said, every `Set-RepoSecret` name matches a `secrets.*` reference in CI and every stage has a check.
- Tell the user how to run it: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File <path>`. After an interruption, the same command continues from the unfinished stage; `-Restart` starts over. For a repeatable setup path, commit it and link it from the README.
