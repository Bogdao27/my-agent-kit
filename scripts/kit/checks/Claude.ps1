param($Root)

. (Resolve-KitPath $SourceRoot 'scripts/kit/Json.ps1')
. (Resolve-KitPath $SourceRoot 'scripts/kit/Claude.ps1')
$settings = '.claude/settings.json'
function Test-KitSessionStart($Config, $Command) {
    if ($Config -isnot [Collections.IDictionary] -or
        $Config['hooks'] -isnot [Collections.IDictionary] -or
        $Config['hooks']['SessionStart'] -isnot [array]) { return $false }
    foreach ($group in $Config['hooks']['SessionStart']) {
        if ($group -isnot [Collections.IDictionary] -or $group['hooks'] -isnot [array]) { continue }
        foreach ($hook in $group['hooks']) {
            if ($hook -is [Collections.IDictionary] -and
                'command'.Equals($hook['type']) -and $Command.Equals($hook['command'])) {
                return $true
            }
        }
    }
    return $false
}

$command = 'powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$CLAUDE_PROJECT_DIR/.claude/hooks/link-skills.ps1"'
try {
    $config = Read-KitJson $Root $settings
    if (!(Test-KitSessionStart $config $command)) {
        New-KitIssue $settings "В hooks.SessionStart нужен обработчик типа command с командой $command."
    }
} catch {
    New-KitIssue $settings $_.Exception.Message
}

$scriptPath = '.claude/hooks/link-skills.ps1'
try {
    [void](Read-KitLinkScript $Root)
} catch {
    New-KitIssue $scriptPath $_.Exception.Message
}
