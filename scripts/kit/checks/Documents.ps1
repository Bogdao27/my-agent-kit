param($Root)

. (Resolve-KitPath $SourceRoot 'scripts/kit/Markdown.ps1')

function Get-KitDocument($Root) {
    '.github/pull_request_template.md'
    'CODING_STANDARDS.md'
    $prefixes = @('')
    foreach ($case in Get-KitCases $Root) { $prefixes += "$case/" }
    foreach ($prefix in $prefixes) {
        "${prefix}AGENTS.md"
        "${prefix}CLAUDE.md"
        foreach ($entry in Get-KitChildren $Root $prefix) {
            switch ($entry.Substring($prefix.Length)) {
                'GLOSSARY.md' { $entry }
                'README.md' { $entry }
                # The root file is listed above as required; a case file is optional.
                'CODING_STANDARDS.md' { if ($prefix) { $entry } }
                'docs' { Get-KitChildren $Root $entry -File -Recurse }
                '.agents' {
                    if ((Get-KitChildren $Root $entry -Directory) -contains "$entry/skills") {
                        Get-KitChildren $Root "$entry/skills" -File -Recurse
                    }
                }
            }
        }
    }
}

foreach ($document in Get-KitDocument $Root) {
    if ($document -notmatch '\.md$') { continue }
    try {
        $text = Read-KitText $Root $document
    } catch {
        New-KitIssue $document "Не удалось прочитать документ. $($_.Exception.Message)"
        continue
    }
    $folder = $document.Substring(0, $document.LastIndexOf('/') + 1)
    if ($document -match '^(cases/[^/]+/)?CLAUDE\.md$') {
        $imports = foreach ($line in Get-KitMarkdownLine $text) {
            if ($line.Text -match '^\s*@\S+\s*$') { $line.Text.Trim() }
        }
        $instructions = @($imports) -match '(^@|[/\\])AGENTS\.md$'
        if (!$instructions) {
            New-KitIssue $document "Нужен импорт @AGENTS.md в отдельной строке. $($imports -join ' ')"
        }
        foreach ($import in $instructions) {
            if ($import -cnotin '@AGENTS.md', '@./AGENTS.md') {
                New-KitIssue $document "Импорт $import. Ожидается @AGENTS.md из того же каталога."
                continue
            }
            try {
                [void](Resolve-KitPath $Root "${folder}AGENTS.md" -Exact)
            } catch {
                New-KitIssue $document "Импорт $import. $($_.Exception.Message)"
            }
        }
    }
    foreach ($link in Get-KitMarkdownLink $text) {
        try {
            $target = Resolve-KitPath $Root ($folder + $link.Path) -Exact
            if ($link.Path -match '[/\\]$' -and ![IO.Directory]::Exists($target)) {
                throw 'Ожидается каталог.'
            }
        } catch {
            New-KitIssue "$document`:$($link.Line)" "Ссылка $($link.Target). $($_.Exception.Message)"
        }
    }
}
