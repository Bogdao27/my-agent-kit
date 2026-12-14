param($Root, $SourceRoot)

$path = 'config/machines.json'
function Assert-RegistryError($Json, $Expected) {
    Write-KitFixture $Root $path $Json
    $result = Invoke-KitCheck $Root
    if (!$result.ExitCode -or $result.Report -notmatch $Expected) {
        throw "Ожидалась ошибка «$Expected». $($result.Report)"
    }
}

Assert-RegistryError '{"machines":{},}' 'config/machines.json.*JSON'
Assert-RegistryError '{"machines":{},"meta":[{"x":true,"\u0078":false}]}' 'config/machines.json.*повтор.*x'

foreach ($invalid in '{}', 'null', '[{"machines":{}}]', '{"machines":[{}]}', '{"Machines":{}}') {
    Assert-RegistryError $invalid 'config/machines.json.*machines.*объект'
}

Write-KitFixture $Root 'docs/agents/issue-tracker-local.md' '# Local'
Write-KitFixture $Root 'docs/agents/issue-tracker-github.md' '# GitHub'
Write-KitFixture $Root 'profiles/a.md' "# A`n`n[local](../docs/agents/issue-tracker-local.md)"
Write-KitFixture $Root 'profiles/b.md' "# B`n`n[GitHub](../docs/agents/issue-tracker-github.md)`n``[local](../docs/agents/issue-tracker-local.md)``"
Write-KitFixture $Root 'profiles/c.md' "# C`n`n[local](../docs/agents/issue-tracker-local.md#abc)"
$valid = @"
{
  "machines": {
    "A": {"computer_name":"alpha", "profile":"profiles/a.md", "tracker":"local"},
    "B": {"computer_name":"beta", "profile":"profiles/b.md", "tracker":"github"},
    "C": {"computer_name":"gamma", "profile":"profiles/c.md", "tracker":"local"}
  },
  "meta":[{"x":true},{"x":null},{"x":-0.1e+1}]
}
"@
Write-KitFixture $Root $path $valid
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Реестр с третьей машиной должен пройти. $($result.Report)" }

Assert-RegistryError '{"machines":{" ":1}}' 'config/machines.json.*имя машины'
Assert-RegistryError '{"machines":{"Q":[{}]}}' 'machines.Q.*объект'
Assert-RegistryError '{"machines":{"Q":{"computer_name":["123"], "profile":" "}}}' 'machines.Q.computer_name.*строк'
Assert-RegistryError $valid.Replace('"profiles/c.md"', '42') 'machines.C.profile.*строк'
Assert-RegistryError $valid.Replace('"github"', 'null') 'machines.B.tracker.*строк'
Assert-RegistryError '{"machines":{"X":{}}}' 'machines.X.tracker.*строк'

Assert-RegistryError $valid.Replace('gamma', 'ALPHA') 'machines.C.computer_name.*ALPHA.*A'
Assert-RegistryError $valid.Replace('github', 'unknown') 'machines.B.tracker.*unknown.*github.*local'
Assert-RegistryError $valid.Replace('c.md', 'missing.md') 'machines.C.profile.*не найден.*missing.md'
Assert-RegistryError $valid.Replace('profiles/c.md', '../c.md') 'machines.C.profile.*за пределами'
Assert-RegistryError $valid.Replace('profiles/c.md', '.scratch/c.md') 'machines.C.profile.*исключён'
Assert-RegistryError $valid.Replace('profiles/c.md', 'profiles/b.md') 'profiles/b.md.*заголовок.*# C'
Assert-RegistryError $valid.Replace('github', 'local') 'profiles/b.md.*issue-tracker-local.md'

$guide = 'docs/agents/issue-tracker-local.md'
$guideFile = Join-Path $Root $guide
[IO.File]::Delete($guideFile)
Assert-RegistryError $valid 'profiles/a.md.*Недоступно руководство.*issue-tracker-local.md'
[void][IO.Directory]::CreateDirectory($guideFile)
Assert-RegistryError $valid 'profiles/a.md.*Недоступно руководство.*issue-tracker-local.md'
