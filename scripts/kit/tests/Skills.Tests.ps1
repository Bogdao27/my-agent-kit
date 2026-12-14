param($Root, $SourceRoot)

$skill = '.agents/skills/new'
Write-KitFixture $Root "$skill/notes.md" 'Draft'
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'new/SKILL.md' -or
    $result.Report -notmatch 'new/agents/openai.yaml') {
    throw "Новый каталог без обоих файлов должен попасть в отчёт. $($result.Report)"
}

$md = "$skill/SKILL.md"
$yaml = "$skill/agents/openai.yaml"
Write-KitFixture $Root $md @'
---
name: new
description: '  ' # placeholder
metadata:
  description: unrelated
---
description: body
'@
Write-KitFixture $Root $yaml @'
display_name: outside
interface:
  short_description: "" # empty
'@
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'SKILL.md.*description' -or
    $result.Report -notmatch 'openai.yaml.*interface.display_name' -or
    $result.Report -notmatch 'openai.yaml.*interface.short_description') {
    throw "Пустые поля и поля вне своего раздела должны дать ошибку. $($result.Report)"
}

$front = @'
---
"name": 'new' # skill
description: "Say \"hello\" #1: go"
argument-hint: "For whom?"
metadata:
  credits:
    name: helper
    disable-model-invocation: true
---
# Body
'@
$interface = @'
'interface':
  display_name: 'It''s #1' # comment
  "short_description": "Test: skill"
'@
Write-KitFixture $Root $md $front
Write-KitFixture $Root $yaml $interface
$result = Invoke-KitCheck $Root
if ($result.ExitCode) {
    throw "Новый skill с метаданными и автоматическим выбором должен пройти. $($result.Report)"
}

$manual = $front.Replace('argument-hint:', "disable-model-invocation: true # manual`nargument-hint:")
$policy = "$interface`npolicy:`n  allow_implicit_invocation: false"
Write-KitFixture $Root $md $manual
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'new/.*disable-model-invocation.*allow_implicit_invocation') {
    throw "Ограничение только у Claude должно дать ошибку. $($result.Report)"
}

Write-KitFixture $Root $yaml $policy
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Ручной режим должен пройти. $($result.Report)" }

Write-KitFixture $Root $md $front
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'new/.*allow_implicit_invocation') {
    throw "Ограничение только у Codex должно дать ошибку. $($result.Report)"
}

Write-KitFixture $Root $yaml $policy.Replace('allow_implicit_invocation', '"allow_implicit_invocatio\u006e"')
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'new/.*allow_implicit_invocation') {
    throw "Экранирование в имени флага скрыло ограничение Codex. $($result.Report)"
}

Write-KitFixture $Root $md $manual.Replace('true #', 'false #')
Write-KitFixture $Root $yaml $policy.Replace('false', 'true')
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Явные значения по умолчанию должны пройти. $($result.Report)" }

Write-KitFixture $Root $md $manual.Replace('true #', 'no #')
Write-KitFixture $Root $yaml $policy.Replace('false', '"true"')
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'SKILL.md.*disable-model-invocation.*true.*false' -or
    $result.Report -notmatch 'openai.yaml.*allow_implicit_invocation.*true.*false') {
    throw "Оба неверных флага должны дать ошибку. $($result.Report)"
}

Write-KitFixture $Root $md $front
Write-KitFixture $Root $yaml $interface
$other = '.agents/skills/other'
Write-KitFixture $Root "$other/SKILL.md" $front
Write-KitFixture $Root "$other/agents/openai.yaml" $interface
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'other/SKILL.md.*name.*other' -or
    $result.Report -notmatch 'Повтор.*name.*new') {
    throw "Нужны ошибки несовпадения с каталогом и повтора имени. $($result.Report)"
}

Write-KitFixture $Root "$other/SKILL.md" $front.Replace("'new'", "'other'")
Write-KitFixture $Root $md $front.Replace('metadata:', '"descriptio\u006e": extra' + "`nmetadata:")
Write-KitFixture $Root $yaml "$interface`n  short_description: repeated`npolicy:`n  foo: 1`npolicy:`n  foo: 2"
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'SKILL.md.*Повтор.*description' -or
    $result.Report -notmatch 'openai.yaml.*Повтор.*interface.short_description' -or
    $result.Report -notmatch 'openai.yaml.*Повтор.*policy') {
    throw "Повтор ключа или его раздела должен дать ошибку. $($result.Report)"
}

Write-KitFixture $Root $md $front
Write-KitFixture $Root $yaml @'
interface:
  display_name: Demo
  extra:
    short_description: wrong level
policy: {allow_implicit_invocation: false}
'@
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'openai.yaml.*interface.short_description' -or
    $result.Report -notmatch 'openai.yaml.*policy') {
    throw "Неверная вложенность и неоднозначный раздел должны дать ошибку. $($result.Report)"
}

Write-KitFixture $Root $yaml $interface
foreach ($bad in '>', '|', '*ref', 'null', '[a,b]', '"broken', '"bad\escape"', 'a: b', '# blank') {
    Write-KitFixture $Root $md "---`nname: new`ndescription: $bad`n---"
    $result = Invoke-KitCheck $Root
    if (!$result.ExitCode -or $result.Report -notmatch 'SKILL.md.*description') {
        throw "Неоднозначное или пустое значение «$bad» не обнаружено. $($result.Report)"
    }
}

Write-KitFixture $Root $md "# Title`nname: new`ndescription: body`n---"
Write-KitFixture $Root "$other/SKILL.md" "---`nname: other`ndescription: incomplete"
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'new/SKILL.md.*---' -or
    $result.Report -notmatch 'other/SKILL.md.*---') {
    throw "Нужны обе границы заголовка в каждом SKILL.md. $($result.Report)"
}

Write-KitFixture $Root $md $front
Write-KitFixture $Root "$other/SKILL.md" $front.Replace("'new'", "'other'")
Write-KitFixture $Root $yaml "---`n$interface`nmetadata.credits:`n  short_description: unrelated"
$result = Invoke-KitCheck $Root
if ($result.ExitCode) {
    throw "Поля за пределами interface не должны влиять на описание. $($result.Report)"
}

Write-KitFixture $Root $yaml @'
interface:
  metadata.credits:
    display_name: Helper
    short_description: Unrelated
'@
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'interface.display_name' -or
    $result.Report -notmatch 'interface.short_description') {
    throw "Вложенные метаданные не заменяют поля interface. $($result.Report)"
}

Write-KitFixture $Root $md "---`nname:new`ndescription: Hello`n---"
Write-KitFixture $Root $yaml $interface
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'SKILL.md.*name') {
    throw "Строка без пробела после двоеточия не задаёт поле name. $($result.Report)"
}
