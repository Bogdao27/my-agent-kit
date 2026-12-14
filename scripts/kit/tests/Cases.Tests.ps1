param($Root, $SourceRoot)

Write-KitFixture $Root 'config/machines.json' '{"machines":{"LAB":{}}}'
Write-KitFixture $Root 'GLOSSARY.md' '# Kit'
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Kit без кейсов должен пройти проверку. $($result.Report)" }

Write-KitFixture $Root 'cases/new/AGENTS.md' '# Instructions'
Write-KitFixture $Root 'cases/new/CLAUDE.md' '@AGENTS.md'
Write-KitFixture $Root 'cases/new/GLOSSARY.md' '# Terms'

$path = 'cases/new/case.json'
function Assert-CaseError($Expected) {
    $result = Invoke-KitCheck $Root
    if (!$result.ExitCode -or $result.Report -notmatch "cases/new/case\.json.*$Expected") {
        throw "Ожидалась ошибка «$Expected» в $path. $($result.Report)"
    }
}

Write-KitFixture $Root $path '{"machine":"LBA"}'
Assert-CaseError 'machine.*LBA'
Write-KitFixture $Root $path '{"machine":"lab"}'
Assert-CaseError 'machine.*lab'

[IO.File]::Delete((Join-Path $Root $path))
Assert-CaseError 'не найден'

Write-KitFixture $Root $path '{"machine":}'
Assert-CaseError 'JSON'
Write-KitFixture $Root $path '{"machine":"LAB","machine":"LAB"}'
Assert-CaseError 'повтор.*machine'

foreach ($invalid in '{}', '{"machine":" "}', '{"machine":["LAB"]}', '[{"machine":"LAB"}]') {
    Write-KitFixture $Root $path $invalid
    Assert-CaseError 'machine.*строк'
}

Write-KitFixture $Root $path '{"machine":"LAB"}'
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Новый кейс должен пройти проверку. $($result.Report)" }

foreach ($document in 'GLOSSARY.md', 'cases/new/AGENTS.md', 'cases/new/CLAUDE.md', 'cases/new/GLOSSARY.md') {
    $file = Join-Path $Root $document
    $text = [IO.File]::ReadAllText($file)
    [IO.File]::Delete($file)
    $result = Invoke-KitCheck $Root
    if (!$result.ExitCode -or !$result.Report.Contains("Ошибка $document ")) {
        throw "Не замечено отсутствие $document. $($result.Report)"
    }
    Write-KitFixture $Root $document $text
}

Write-KitFixture $Root 'cases/other/case.json' '{"machine":null}'
Write-KitFixture $Root 'config/machines.json' '{'
[IO.File]::Delete((Join-Path $Root 'cases/new/GLOSSARY.md'))
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'config/machines\.json.*свер' -or
    $result.Report -notmatch 'cases/other/case\.json.*machine' -or
    $result.Report -notmatch 'cases/new/GLOSSARY\.md') {
    throw "Сбой реестра должен объяснять пропуск сверки и не скрывать отсутствие словаря. $($result.Report)"
}
