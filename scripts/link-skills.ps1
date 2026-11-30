# Links .claude/skills to .agents/skills so Claude Code finds the shared skills.
# Safe to run again: an existing correct link is left as is.
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$target = Join-Path $root '.agents\skills'
$claudeDir = Join-Path $root '.claude'
$link = Join-Path $claudeDir 'skills'

if (-not (Test-Path -LiteralPath $target -PathType Container)) {
    throw "Skills folder not found: $target"
}

$existing = Get-Item -LiteralPath $link -Force -ErrorAction SilentlyContinue
if ($existing) {
    if ($existing.LinkType -eq 'Junction' -and @($existing.Target)[0] -eq $target) {
        Write-Host "Already linked: $link"
        exit 0
    }
    throw "$link already exists and is not a junction to $target. Move or remove it, then run this script again."
}

New-Item -ItemType Directory -Force -Path $claudeDir | Out-Null
New-Item -ItemType Junction -Path $link -Target $target | Out-Null
Write-Host "Linked: $link -> $target"
