param($Root)

. (Resolve-KitPath $SourceRoot 'scripts/kit/Machines.ps1')
. (Resolve-KitPath $SourceRoot 'scripts/kit/Markdown.ps1')
$path = 'config/machines.json'
try {
    $machines = Get-KitMachines $Root
} catch {
    New-KitIssue $path $_.Exception.Message
    return
}

$computers = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($name in $machines.psbase.Keys) {
    if ([string]::IsNullOrWhiteSpace($name)) {
        New-KitIssue $path 'В machines задано пустое имя машины.'
        continue
    }
    $entry = $machines[$name]
    if ($entry -isnot [Collections.IDictionary]) {
        New-KitIssue $path "Запись machines.$name должна быть объектом JSON."
        continue
    }

    $fields = @{}
    foreach ($field in 'computer_name', 'profile', 'tracker') {
        if ($entry[$field] -isnot [string] -or [string]::IsNullOrWhiteSpace($entry[$field])) {
            New-KitIssue $path "В machines.$name.$field нужна непустая строка."
        } else {
            $fields[$field] = $entry[$field]
        }
    }

    $computer = $fields['computer_name']
    if ($computer) {
        if ($computers.ContainsKey($computer)) {
            New-KitIssue $path "machines.$name.computer_name «$computer» уже указано у машины $($computers[$computer])."
        } else {
            $computers[$computer] = $name
        }
    }

    $tracker = $fields['tracker']
    if ($tracker -and $tracker -cnotin 'github', 'local') {
        New-KitIssue $path "В machines.$name.tracker указано «$tracker». Ожидается github или local."
        $tracker = $null
    }

    $profile = $fields['profile']
    if (!$profile) { continue }
    try {
        $text = Read-KitText $Root $profile
    } catch {
        New-KitIssue $path "Не удалось прочитать machines.$name.profile «$profile». $($_.Exception.Message)"
        continue
    }
    $title = [regex]::Match($text, '\A\s*#[ \t]+([^\r\n]+)').Groups[1].Value.Trim()
    if (!$title.Equals($name)) {
        New-KitIssue $profile "Ожидается заголовок «# $name»."
    }
    if (!$tracker) { continue }
    $guide = "docs/agents/issue-tracker-$tracker.md"
    try {
        $expected = Resolve-KitPath $Root $guide -Exact
        [IO.File]::OpenRead($expected).Dispose()
    } catch {
        New-KitIssue $profile "Недоступно руководство $guide. $($_.Exception.Message)"
        continue
    }

    $linked = $false
    foreach ($link in Get-KitMarkdownLink $text) {
        try {
            $target = [IO.Path]::Combine([IO.Path]::GetDirectoryName($profile), $link.Path)
            $actual = Resolve-KitPath $Root $target -Exact
        } catch { continue }
        if ($actual.Equals($expected)) {
            $linked = $true
            break
        }
    }
    if (!$linked) {
        New-KitIssue $profile "Для машины $name нужна ссылка на $guide."
    }
}
