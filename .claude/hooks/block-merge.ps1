# PreToolUse hook for Bash and PowerShell: merging is the user's call
# (see "Pull requests" in AGENTS.md), so the agent's merge commands are denied.
# `deny` rather than `ask`: bypass permissions mode skips `ask`, but not `deny`.
# Merge here means `gh pr merge`, or `git push` to main.
$ErrorActionPreference = 'Stop'

[Console]::InputEncoding = [System.Text.Encoding]::UTF8
$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
$command = [string]$payload.tool_input.command

# Match only where a command starts (line start or after ; & | ( {), so a
# commit message that mentions these commands is not mistaken for one.
$start   = '(?m)(^|[;&|({])\s*'
$isMerge = ($command -match "$start" + 'gh\s+pr\s+merge\b') -or
           ($command -match "$start" + 'git(\s+-C\s+\S+)?\s+push\b[^;&|\r\n]*[\s:+]main(?=$|[\s;&|])')
if (-not $isMerge) { exit 0 }

@{
    hookSpecificOutput = @{
        hookEventName            = 'PreToolUse'
        permissionDecision       = 'deny'
        permissionDecisionReason = 'Merging is the user''s call (AGENTS.md, Pull requests): leave the pull request open and tell the user it is ready to merge.'
    }
} | ConvertTo-Json -Compress
