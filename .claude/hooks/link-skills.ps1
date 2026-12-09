# Ensures .claude/skills is a directory junction to .agents/skills.
# Junctions need no admin rights on Windows, but git does not store them,
# so this runs at every Claude Code SessionStart (and can be run by hand).
$ErrorActionPreference = 'Stop'

$root   = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$target = Join-Path $root '.agents\skills'
$link   = Join-Path $root '.claude\skills'

if (-not (Test-Path $target)) {
    Write-Output "link-skills: $target not found, skipping"
    exit 0
}

$item = Get-Item $link -Force -ErrorAction SilentlyContinue
if ($item) {
    if ($item.LinkType -in 'Junction', 'SymbolicLink') {
        $current = @($item.Target)[0]
        if ((Resolve-Path $current -ErrorAction SilentlyContinue).Path -eq (Resolve-Path $target).Path) {
            exit 0  # already correct
        }
        # stale link: remove only the link, never the target contents
        [System.IO.Directory]::Delete($link)
    } else {
        Write-Output "link-skills: $link is a real folder, not a link; leaving it untouched"
        exit 0
    }
}

New-Item -ItemType Junction -Path $link -Target $target | Out-Null
Write-Output "link-skills: linked .claude\skills -> .agents\skills"
