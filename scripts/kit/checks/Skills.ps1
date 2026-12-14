param($Root)

function Read-SkillValue([string]$Value) {
    if ($Value -cmatch '^("(?:[^"\\]|\\(?:["\\/bfnrt]|u[0-9a-fA-F]{4}))*")(?:\s+#.*)?$') {
        return (ConvertFrom-Json -InputObject $Matches[1])
    }
    if ($Value -match "^'((?:[^']|'')*)'(?:\s+#.*)?$") {
        return $Matches[1].Replace("''", "'")
    }
    $plain = ($Value -replace '(^|\s+)#.*$', '').Trim()
    if ($plain -match '^["''|>&*!%@\[\]{}]|^(-|\?)(\s|$)|:(\s|$)|^(null|~)$') {
        throw 'Ожидается однострочный текст. Для специальных символов используй кавычки.'
    }
    return $plain
}

function Read-SkillFields($Path, $Fields, $Required, $Flag, $EffectiveFlag) {
    try {
        $lines = (Read-KitText $Root $Path) -split '\r?\n'
    } catch {
        New-KitIssue $Path "Не удалось прочитать файл. $($_.Exception.Message)"
        return
    }

    $frontMatter = $Path.EndsWith('.md')
    $sections = @('interface', 'policy')
    if ($frontMatter) {
        if ($lines[0] -notmatch '^---\s*$') {
            New-KitIssue $Path 'Начни заголовок строкой --- в начале файла.'
            return
        }
        $sections = @()
    }
    $seen = @{}
    $indent = 0
    $section = ''
    $start = [int]$frontMatter
    for ($i = $start; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        if ($line -match '^---\s*$') {
            if ($frontMatter) { break }
            if ($seen.Count) { New-KitIssue $Path 'Ожидается один документ YAML.' }
            continue
        }
        if ($line -match '^\s*(#|$)') { continue }
        # Determine scope before filtering keys, including unknown metadata.
        $entry = $line.TrimStart(' ')
        $spaces = $line.Length - $entry.Length
        if (!$spaces) {
            $section = ''
            $indent = 0
        } else {
            if ($section -cnotin $sections) { continue }
            if (!$indent) { $indent = $spaces }
            if ($spaces -ne $indent) { continue }
        }
        if ($entry -notmatch '^([\w-]+|"(?:[^"\\]|\\.)*"|''(?:[^'']|'''')*'') *:(.*)$') {
            if ($entry -match '^["'']') { New-KitIssue $Path "Не удалось прочитать ключ в строке $($i + 1)." }
            continue
        }
        $key = $Matches[1]
        $raw = $Matches[2]
        if ($key -match '^["'']') {
            try {
                $key = Read-SkillValue $key
            } catch {
                New-KitIssue $Path "Ключ в строке $($i + 1). $($_.Exception.Message)"
                continue
            }
            if ($key -notmatch '^[\w-]+$') { continue }
        }
        if ($spaces) { $key = "$section.$key" }
        else { $section = $key }
        if ($key -cnotin ($Required + $sections + $Flag)) { continue }
        if ($seen[$key]) {
            New-KitIssue $Path "Повтор поля $key в строках $($seen[$key]) и $($i + 1)."
            continue
        }
        $seen[$key] = $i + 1
        if ($raw -match '^\S') {
            New-KitIssue $Path "Поле $key, строка $($i + 1). После двоеточия нужен пробел."
            continue
        }
        $value = $raw.Trim()
        if ($key -cin $sections) {
            if ($value -and !$value.StartsWith('#')) {
                New-KitIssue $Path "Для раздела $key нужны вложенные поля с отступом на отдельных строках."
            }
        } elseif ($key -ceq $Flag) {
            $flagValue = $value -replace '\s+#.*',''
            if ($flagValue -cnotin 'true', 'false') {
                New-KitIssue $Path "Поле $key должно содержать true или false без кавычек."
                $EffectiveFlag = $null
            } else {
                $EffectiveFlag = $flagValue
            }
        } elseif ($key -cin $Required) {
            try {
                $text = Read-SkillValue $value
                if ([string]::IsNullOrWhiteSpace($text)) { throw "Заполни поле $key." }
                $Fields[$key] = $text
            } catch {
                New-KitIssue $Path "Поле $key, строка $($i + 1). $($_.Exception.Message)"
            }
        }
    }

    if ($frontMatter -and $i -eq $lines.Count) {
        New-KitIssue $Path 'Заверши заголовок отдельной строкой ---.'
        return
    }
    $Fields[$Flag] = $EffectiveFlag
    foreach ($key in $Required) {
        if (!$seen[$key]) { New-KitIssue $Path "Заполни поле $key." }
    }
}

$names = @{}
foreach ($skill in Get-KitChildren $Root '.agents/skills' -Directory) {
    $fields = @{}
    Read-SkillFields "$skill/SKILL.md" $fields @('name', 'description') 'disable-model-invocation' 'false'
    Read-SkillFields "$skill/agents/openai.yaml" $fields @('interface.display_name', 'interface.short_description') 'policy.allow_implicit_invocation' 'true'

    $name = $fields['name']
    if ($name) {
        $folder = [IO.Path]::GetFileName($skill)
        if (!$name.Equals($folder)) {
            New-KitIssue "$skill/SKILL.md" "Поле name равно «$name». Ожидается имя каталога «$folder»."
        }
        if ($names.ContainsKey($name)) {
            New-KitIssue "$skill/SKILL.md" "Повтор name «$name». Уже встречается в $($names[$name])/SKILL.md."
        } else {
            $names[$name] = $skill
        }
    }

    $disabled = $fields['disable-model-invocation']
    if ($disabled -and $disabled -eq $fields['policy.allow_implicit_invocation']) {
        $expected = if ($disabled -eq 'true') { 'false' } else { 'true' }
        New-KitIssue "$skill/agents/openai.yaml" "Разные режимы запуска. Для disable-model-invocation=$disabled ожидается policy.allow_implicit_invocation=$expected."
    }
}
