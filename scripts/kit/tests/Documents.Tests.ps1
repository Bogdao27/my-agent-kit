param($Root, $SourceRoot)

foreach ($prefix in '', 'cases/one/', 'cases/two/') {
    Write-KitFixture $Root "${prefix}AGENTS.md" '[Terms](./GLOSSARY.md)'
    Write-KitFixture $Root "${prefix}CLAUDE.md" '@AGENTS.md'
    Write-KitFixture $Root "${prefix}GLOSSARY.md" '# Terms'
}
Write-KitFixture $Root 'docs/agents/guide.md' "[Folder](../adr/)`n[Decision](../adr/one.md#why)"
Write-KitFixture $Root 'docs/adr/one.md' '# Decision'
$template = '.github/pull_request_template.md'
Write-KitFixture $Root $template '## Что изменилось [Guide](../docs/agents/guide.md)'
# cases/two has no standards of its own and must still pass.
$standards = 'CODING_STANDARDS.md'
Write-KitFixture $Root $standards '[Checks](docs/agents/guide.md)'
Write-KitFixture $Root "cases/one/$standards" "[Base](../../$standards)"
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Корректные ссылки не прошли проверку. $($result.Report)" }

foreach ($required in $template, $standards) {
    [IO.File]::Delete((Join-Path $Root $required))
    $result = Invoke-KitCheck $Root
    if (!$result.ExitCode -or !$result.Report.Contains("Ошибка $required ")) {
        throw "Не замечено отсутствие $required. $($result.Report)"
    }
    Write-KitFixture $Root $required '# Restored'
}

[IO.File]::Delete((Join-Path $Root 'docs/adr/one.md'))
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'docs/agents/guide.md:2.*\.\./adr/one.md#why') {
    throw "Удалённый документ не обнаружен. $($result.Report)"
}

Write-KitFixture $Root 'docs/adr/one.md' '[Guide](../AGENTS/guide.md)'
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'docs/adr/one.md.*\.\./AGENTS/guide.md.*регистр') {
    throw "Неверный регистр пути не обнаружен. $($result.Report)"
}

Write-KitFixture $Root 'docs/adr/one.md' '[Folder](../agents/guide.md/)'
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'docs/adr/one.md.*\.\./agents/guide.md/.*каталог') {
    throw "Ссылка на каталог ведёт к обычному файлу. $($result.Report)"
}

Write-KitFixture $Root 'docs/adr/one.md' @'
[Site](https://example.invalid/x) [Network](//server/share) [File](file:///outside)
[Anchor](#here) [Example](../../cases/<case>/AGENTS.md) [Template]({name}/demo)
`[Example](one)` and ``[Example](two`)``
    [Indented](three)
```markdown
[Example](four)
```
~~~md
[Example](five)
~~~
> ```markdown
> [Quoted](six)
> ```
'@
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Нужно пропускать примеры и внешние ссылки. $($result.Report)" }

Write-KitFixture $Root 'docs/adr/one.md' @'
    - [Code](ignored.md)

1. Parent
    - [Nested](missing.md)

          [Code](ignored.md)

> 1. Quoted

    - [Code](ignored.md)
'@
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'one.md:4.*missing.md' -or $result.Report -match 'ignored.md') {
    throw "Нужно проверить ссылку вложенного списка и пропустить блоки кода. $($result.Report)"
}
Write-KitFixture $Root 'docs/adr/one.md' '# Restored'

$documents = @(
    'AGENTS.md', 'GLOSSARY.md', '.agents/skills/new/notes.md', '.github/pull_request_template.md',
    'CODING_STANDARDS.md', 'cases/one/CODING_STANDARDS.md',
    'cases/one/AGENTS.md', 'cases/one/GLOSSARY.md', 'cases/two/docs/adr/two.md'
)
foreach ($document in $documents) {
    Write-KitFixture $Root $document '`[Example](ignored)` [Missing](lost.md)'
}
$result = Invoke-KitCheck $Root
foreach ($document in $documents) {
    if (!$result.ExitCode -or !$result.Report.Contains("$document`:1") -or $result.Report -match 'ignored') {
        throw "Нет точной диагностики для $document. $($result.Report)"
    }
    Write-KitFixture $Root $document '# Restored'
}

Write-KitFixture $Root 'CLAUDE.md' '@missing.md'
Write-KitFixture $Root 'cases/one/CLAUDE.md' '@../two/AGENTS.md'
Write-KitFixture $Root 'cases/two/CLAUDE.md' '`@AGENTS.md`'
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'CLAUDE.md.*@missing.md' -or
    $result.Report -notmatch 'cases/one/CLAUDE.md.*@\.\./two/AGENTS.md' -or
    $result.Report -notmatch 'cases/two/CLAUDE.md.*@AGENTS.md') {
    throw "Сломанный, чужой или отсутствующий импорт не обнаружен. $($result.Report)"
}

foreach ($prefix in '', 'cases/one/', 'cases/two/') {
    Write-KitFixture $Root "${prefix}CLAUDE.md" '@./AGENTS.md'
}
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Корректный импорт отклонён. $($result.Report)" }

Write-KitFixture $Root 'cases/two/CLAUDE.md' "@AGENTS.md`n@../one/AGENTS.md"
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'cases/two/CLAUDE.md.*@\.\./one/AGENTS.md') {
    throw "Собственный импорт скрыл чужую инструкцию. $($result.Report)"
}
Write-KitFixture $Root 'cases/two/CLAUDE.md' '@AGENTS.md'

[IO.File]::Delete((Join-Path $Root 'cases/one/AGENTS.md'))
$result = Invoke-KitCheck $Root
if (!$result.ExitCode -or $result.Report -notmatch 'cases/one/CLAUDE.md.*@\./AGENTS.md') {
    throw "Не показана ссылка на удалённую инструкцию. $($result.Report)"
}

Write-KitFixture $Root 'cases/one/AGENTS.md' '# Restored'
Write-KitFixture $Root 'docs/agents/ещё текст.md' '# More'
Write-KitFixture $Root 'docs/agents/more.md' @'
[`Guide`](ещё%20текст.md#more "More") [Guide](<ещё текст.md>)
'@
$result = Invoke-KitCheck $Root
if ($result.ExitCode) { throw "Ссылка с пробелами и заголовком отклонена. $($result.Report)" }

$copy = Join-Path $Root 'copy'
Write-KitFixture $Root 'outside/outside.md' '[Outside](never-read.md)'
Write-KitFixture $copy 'AGENTS.md' '[Escape](../outside/outside.md) [Via junction](linked/outside.md)'
Write-KitFixture $copy 'CLAUDE.md' '@AGENTS.md'
New-Item -ItemType Junction -Path (Join-Path $copy 'linked') -Target (Join-Path $Root 'outside') | Out-Null
$result = Invoke-KitCheck $copy
if (!$result.ExitCode -or $result.Report -notmatch '\.\./outside/outside.md.*за пределами' -or
    $result.Report -notmatch 'linked/outside.md.*запрещён' -or $result.Report -match 'never-read') {
    throw "Не отклонены пути за пределы репозитория. $($result.Report)"
}
