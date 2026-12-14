# Kit validation

From the repository root in Windows PowerShell 5.1, run the following command before and after a kit change.

```powershell
.\scripts\kit\Test-Kit.ps1
```

If the local execution policy is `Restricted`, run the trusted checkout in a separate process. This override lasts only for that process.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\kit\Test-Kit.ps1
```

The command runs offline with Windows and .NET alone. It checks files on disk, including untracked edits, regardless of the current computer name. It runs each group's tests and a combined example in a fresh temporary directory. Tests need a writable temporary location supporting NTFS junctions. The runner removes its test data even on failure.

Read the Russian report by group. `ОК` means the group passed. Follow each error's relative path and field or line, then rerun the command. Independent groups continue after failures. Check `$LASTEXITCODE` immediately after the run.

- `0` means all checks and tests ran and passed. Warnings are allowed.
- `1` means an error, a failed test, an unavailable required check or a cleanup failure.

## CI

The [Kit workflow](../../.github/workflows/kit.yml) runs the separate-process command above in Windows PowerShell 5.1 on every pull request into `main`, drafts and case-only changes included, on every push to `main` and on manual dispatch. Its single check is named `Test-Kit`. It passes only when the command exits with `0`, and the log starts with the PowerShell version followed by the same Russian report.

See the result in the PR checks, with `gh pr checks <pr>`, or with `gh run list --workflow kit.yml` and `gh run view <run> --log`. [Main protection](main-protection.md) requires this check by name. Renaming the job renames the check, so follow that document first.

CI checks the commit GitHub built, not local untracked edits, so run the command locally first. It does not lint the workflow itself.

## Coverage

- **Machines and cases.** Check every [registry](../../config/machines.json) entry, computer name uniqueness ignoring case, profile heading and matching tracker guide. Check each direct case directory for a registered `machine` in `case.json`, both instruction files and the glossary. The kit glossary is required too. JSON checks include duplicate keys within an object, also in project Claude settings.
- **Documents.** In the root and each case, check `AGENTS.md`, `CLAUDE.md`, `GLOSSARY.md`, `README.md` and `CODING_STANDARDS.md` where present and Markdown under `docs/` and `.agents/skills/`. In the root, `CODING_STANDARDS.md` and the PR template `.github/pull_request_template.md` are required. Each `CLAUDE.md` at the root or case level must import its own `@AGENTS.md` or `@./AGENTS.md` on a separate line.
- **Skills.** Each directory in the kit's `.agents/skills/` needs a unique `name` matching the directory and a `description` in the `SKILL.md` header between `---` lines. Fill in `interface.display_name` and `interface.short_description` in `agents/openai.yaml`. For explicit invocation set `disable-model-invocation: true` in the header and `allow_implicit_invocation: false` under `policy` in YAML. Defaults are `false` and `true`, respectively, allowing automatic selection.
- **PowerShell.** Parse `.ps1`, `.psm1` and `.psd1` directly in the kit root and recursively under `scripts/`, `.claude/hooks/` and `.agents/skills/` without executing the scanned text. Save scripts as UTF-8 with a BOM when they contain Cyrillic.

### Claude

In [project settings](../../.claude/settings.json), a `hooks.SessionStart` group must contain a hook of type `command` with this exact decoded value.

```text
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$CLAUDE_PROJECT_DIR/.claude/hooks/link-skills.ps1"
```

The runner never executes commands from settings. It tests junction handling on a temporary copy of [link-skills.ps1](../../.claude/hooks/link-skills.ps1) after verifying syntax and SHA-256. A changed hash blocks that test. Review the hook before updating the expected digest in [Claude.ps1](../../scripts/kit/Claude.ps1). Hash the UTF-8 text without BOM after converting CRLF to LF.

## Parsing limits and exclusions

- **Markdown.** Use single-line inline links such as `[guide](../guide.md#topic)`. Relative files and directories must match case exactly. Spaces can be percent-encoded or the destination enclosed in angle brackets. The checker ignores fragments, external and absolute addresses, placeholders such as `<case>` or `{name}`, inline code and fenced or indented code blocks. In space-indented lists, code indentation starts at the item's content column. Reference links, multiline markup, deeply nested parentheses and HTML are outside the supported subset.
- **YAML.** Use space-indented mappings with one field per line and a space after the colon. Use single-line text, plain or quoted. Double single quotes inside single-quoted strings. Use JSON escapes in double-quoted keys and values. Flags accept only unquoted lowercase `true` or `false`. Repeated checked keys fail. Extra metadata is allowed. Flow mappings, aliases, block scalars and full YAML syntax validation are outside this check.
- The runner leaves working files unchanged and skips reparse points including `.claude/skills`, Git metadata, the local tracker, personal settings and common build and data directories. Build and data directory names such as `build` and `out` are allowed as case and skill names. See [Files.ps1](../../scripts/kit/Files.ps1) for the exclusion list. Relative paths leaving the checkout or crossing a junction fail without opening the target. No case builds, client sessions or online checks run.
