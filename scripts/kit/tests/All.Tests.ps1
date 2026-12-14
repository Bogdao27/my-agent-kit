param($Root, $SourceRoot)

# A case or skill may have the same name as an output directory.
foreach ($prefix in '', 'cases/build/') {
    Write-KitFixture $Root "${prefix}AGENTS.md" '[Terms](GLOSSARY.md)'
    Write-KitFixture $Root "${prefix}CLAUDE.md" '@AGENTS.md'
    Write-KitFixture $Root "${prefix}GLOSSARY.md" '# Terms'
}
Write-KitFixture $Root '.github/pull_request_template.md' '## Что изменилось'
Write-KitFixture $Root 'CODING_STANDARDS.md' '# Coding standards'
Write-KitFixture $Root 'scripts/example.ps1' '42'
Write-KitFixture $Root '.claude/settings.json' @'
{"hooks":{"SessionStart":[{"hooks":[{"type":"command","command":"powershell.exe -NoProfile -ExecutionPolicy Bypass -File \"$CLAUDE_PROJECT_DIR/.claude/hooks/link-skills.ps1\""}]}]}}
'@
$hook = '.claude/hooks/link-skills.ps1'
Write-KitFixture $Root $hook (Read-KitText $SourceRoot $hook) -Bom

Write-KitFixture $Root 'config/machines.json' @'
{"machines":{"LAB":{"computer_name":"test-lab","profile":"docs/lab.md","tracker":"local"}}}
'@
Write-KitFixture $Root 'docs/lab.md' "# LAB`n[Local](agents/issue-tracker-local.md)"
Write-KitFixture $Root 'docs/agents/issue-tracker-local.md' '# Local'
$case = 'cases/build/case.json'
Write-KitFixture $Root $case '{"machine":"LAB"}'
Write-KitFixture $Root '.agents/skills/out/SKILL.md' "---`nname: out`ndescription: Example`n---"
$yaml = '.agents/skills/out/agents/openai.yaml'
$interface = "interface:`n  display_name: Demo`n  short_description: Example"
Write-KitFixture $Root $yaml $interface

$clean = Invoke-KitCheck $Root -All
if ($clean.ExitCode) { throw "Новая машина, кейс и skill должны пройти вместе. $($clean.Report)" }

Write-KitFixture $Root $case '{"machine":"UNKNOWN"}'
Write-KitFixture $Root $yaml "$interface`npolicy:`n  allow_implicit_invocation: false"
$result = Invoke-KitCheck $Root -All
if (!$result.ExitCode -or !$result.Report.Contains($case) -or !$result.Report.Contains($yaml)) {
    throw "В отчёте нужны оба пути с ошибками. $($result.Report)"
}

Write-KitFixture $Root $case '{"machine":"LAB"}'
$result = Invoke-KitCheck $Root -All
if (!$result.ExitCode -or $result.Report.Contains($case) -or !$result.Report.Contains($yaml)) {
    throw "После исправления кейса должна остаться ошибка skill. $($result.Report)"
}

Write-KitFixture $Root $yaml $interface
$result = Invoke-KitCheck $Root -All
if ($result.ExitCode -or $result.Report -cne $clean.Report) {
    throw "После обоих исправлений нужен исходный отчёт. $($result.Report)"
}
