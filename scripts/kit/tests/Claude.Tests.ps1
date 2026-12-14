param($Root, $SourceRoot)

$settings = '.claude/settings.json'
$scriptPath = '.claude/hooks/link-skills.ps1'

function Assert-ClaudeError($Json, $Expected) {
    Write-KitFixture $Root $settings $Json
    $result = Invoke-KitCheck $Root
    if (!$result.ExitCode -or $result.Report -notmatch $Expected) {
        throw "Ожидалась ошибка «$Expected». $($result.Report)"
    }
}

Assert-ClaudeError '{"hooks":' 'settings.json.*JSON'
Assert-ClaudeError '{"hooks":{"SessionStart":[],"SessionStart":[]}}' 'settings.json.*повтор.*SessionStart'

$valid = @'
{"hooks":{"SessionStart":[{"hooks":[{"type":"command","command":"powershell.exe -NoProfile -ExecutionPolicy Bypass -File \"$CLAUDE_PROJECT_DIR/.claude/hooks/link-skills.ps1\""}]}]}}
'@
Assert-ClaudeError $valid 'link-skills.ps1.*не найден'

$marker = Join-Path $Root 'side-effect'
Write-KitFixture $Root $scriptPath "Set-Content -LiteralPath '$marker' -Value 1" -Bom
Assert-ClaudeError $valid 'link-skills.ps1.*SHA-256'
if ([IO.File]::Exists($marker)) { throw 'Запущен подменённый скрипт.' }
Write-KitFixture $Root $scriptPath 'if ('
Assert-ClaudeError $valid 'link-skills.ps1.*синтаксис'

. (Resolve-KitPath $SourceRoot 'scripts/kit/Claude.ps1')
try {
    $reviewed = Read-KitLinkScript $SourceRoot
} catch {
    throw "Не удалось подготовить копию $scriptPath. $($_.Exception.Message)"
}
Write-KitFixture $Root $scriptPath $reviewed -Bom
Write-KitFixture $Root $settings $valid
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Исправный SessionStart должен пройти. $($result.Report)" }

$expected = 'settings.json.*SessionStart.*link-skills.ps1'
Assert-ClaudeError '{}' $expected
Assert-ClaudeError $valid.Replace('SessionStart', 'SessionEnd') $expected
Assert-ClaudeError $valid.Replace('link-skills.ps1', 'other.ps1') $expected
Assert-ClaudeError $valid.Replace('"type":"command"', '"type":"prompt"') $expected

$injected = "Set-Content -LiteralPath '$marker' -Value 1" | ConvertTo-Json -Compress
$bad = $valid.Replace('powershell.exe', $injected.Trim('"') + '; powershell.exe')
Assert-ClaudeError $bad $expected
if ([IO.File]::Exists($marker)) { throw 'Запущена команда из настроек Claude.' }

$project = Join-Path $Root 'Временный проект'
$link = Join-Path $project '.claude/skills'
$target = Join-Path $project '.agents/skills'

function Assert-SkillsLink {
    $item = Get-Item -LiteralPath $link -Force
    if ($item.LinkType -ne 'Junction' -or @($item.Target)[0] -ne $target) {
        throw 'Ожидалась ссылка .claude/skills на временный каталог .agents/skills.'
    }
    if ((Read-KitText $target 'keep.txt') -cne 'current') { throw 'Изменены файлы в .agents/skills.' }
}

# Only the fixed, verified copy can run, irrespective of the command in settings.
Write-KitFixture $project $scriptPath $reviewed -Bom
function Invoke-LinkCopy {
    Push-Location -LiteralPath $project
    try {
        $copy = Resolve-KitPath $project $scriptPath
        $output = & "$PSHOME/powershell.exe" -NoProfile -NonInteractive -ExecutionPolicy Bypass -File $copy
        if ($LASTEXITCODE) { throw "Код $LASTEXITCODE. $output" }
    } catch {
        throw "Ошибка теста $scriptPath. $($_.Exception.Message)"
    } finally {
        Pop-Location
    }
}

Invoke-LinkCopy
$claude = [IO.DirectoryInfo]::new((Join-Path $project '.claude'))
if ($claude.GetFileSystemInfos('skills').Length) {
    throw 'Без исходного каталога .agents/skills ссылка не должна создаваться.'
}

Write-KitFixture $target 'keep.txt' 'current'
Invoke-LinkCopy
Assert-SkillsLink

$created = (Get-Item -LiteralPath $link -Force).CreationTimeUtc
Invoke-LinkCopy
Assert-SkillsLink
if ((Get-Item -LiteralPath $link -Force).CreationTimeUtc -ne $created) {
    throw 'Повторный запуск пересоздал исправную ссылку.'
}

$old = Join-Path $project 'Старые skills'
Write-KitFixture $old 'keep.txt' 'previous'
[IO.Directory]::Delete($link)
New-Item -ItemType Junction -Path $link -Target $old | Out-Null
Invoke-LinkCopy
Assert-SkillsLink
if ((Read-KitText $old 'keep.txt') -cne 'previous') { throw 'Изменены файлы в прежней цели ссылки.' }

[IO.Directory]::Delete($link)
Write-KitFixture $link 'keep.txt' 'real'
Invoke-LinkCopy
if (((Get-Item -LiteralPath $link -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) -or
    (Read-KitText $link 'keep.txt') -cne 'real') {
    throw 'Изменена обычная папка .claude/skills.'
}
