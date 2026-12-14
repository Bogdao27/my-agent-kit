param($Root, $SourceRoot)

$marker = Join-Path $Root 'side-effect'
Write-KitFixture $Root 'scripts/kit/test.ps1' "Set-Content -LiteralPath '$marker' -Value 1" -Bom
Write-KitFixture $Root '.claude/hooks/link-skills.ps1' "'Привет'" -Bom
$result = Invoke-KitCheck $Root
if ($result.ExitCode -ne 0 -or (Test-Path -LiteralPath $marker)) {
    throw "Исправные скрипты должны пройти без выполнения. $($result.Report)"
}

Write-KitFixture $Root 'cases/demo/app.ps1' 'if ('
Write-KitFixture $Root '.agents/skills/build/dist/ignore.ps1' 'if ('
Write-KitFixture $Root '.agents/skills/build/scripts/task.psm1' 'if ('
Write-KitFixture $Root 'setup.ps1' 'if ('
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'setup.ps1:1' -or
    $result.Report -notmatch '.agents/skills/build/scripts/task.psm1:1' -or
    $result.Report -match 'app.ps1|ignore.ps1') {
    throw "Нужно проверить скрипты в корне и skills, пропустить кейсы и сборки. $($result.Report)"
}
Write-KitFixture $Root '.agents/skills/build/scripts/task.psm1' '42'
Write-KitFixture $Root 'setup.ps1' '42'

Write-KitFixture $Root 'scripts/kit/new/bad.ps1' "1`nif ("
Write-KitFixture $Root '.claude/hooks/link-skills.ps1' "}"
Write-KitFixture $Root 'scripts/new-script.ps1' 'if ('
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'scripts/new-script.ps1:1' -or
    $result.Report -notmatch 'scripts/kit/new/bad.ps1:2' -or
    $result.Report -notmatch '.claude/hooks/link-skills.ps1:1') {
    throw "Не все ошибки синтаксиса попали в отчёт. $($result.Report)"
}

Write-KitFixture $Root 'scripts/new-script.ps1' '42'
Write-KitFixture $Root 'scripts/kit/new/bad.ps1' "'Привет'"
Write-KitFixture $Root '.claude/hooks/link-skills.ps1' "'Привет'" -Bom
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'bad.ps1.*UTF-8.*BOM' -or
    $result.Report -match 'link-skills.ps1') {
    throw "Не распознана кириллица без BOM. $($result.Report)"
}

Write-KitFixture $Root 'scripts/kit/new/bad.ps1' '42'
foreach ($folder in '.git', 'build', 'bin', 'obj', 'dist', 'node_modules') {
    Write-KitFixture $Root "scripts/kit/$folder/ignored.ps1" 'if ('
}
Write-KitFixture $Root '.claude/skills/ignored.ps1' 'if ('
New-Item -ItemType Junction -Path (Join-Path $Root 'scripts/kit/linked') -Target (Join-Path $Root '.claude/skills') | Out-Null
$result = Invoke-KitCheck $Root
if ($result.ExitCode -or !(Test-Path -LiteralPath (Join-Path $Root '.claude/skills/ignored.ps1'))) {
    throw "Проверка затронула исключённые пути. $($result.Report)"
}

$result = Invoke-KitCheck (Join-Path $Root 'missing')
if (!$result.ExitCode -or $result.Report -notmatch 'Скрипты PowerShell.*scripts.*Не удалось') {
    throw "Не показана недоступная проверка. $($result.Report)"
}
