param($Root)

foreach ($path in @('scripts/kit', '.claude/hooks')) {
    try {
        $scripts = Get-KitChildren $Root $path -File -Recurse
    } catch {
        New-KitIssue $path "Не удалось выполнить проверку. $($_.Exception.Message)"
        continue
    }
    foreach ($relative in $scripts) {
        if ($relative -notmatch '\.ps(m1|d1|1)$') { continue }
        try {
            $bytes = [IO.File]::ReadAllBytes((Resolve-KitPath $Root $relative))
            $text = [Text.UTF8Encoding]::new($false, $true).GetString($bytes)
            if ($text.StartsWith([string][char]0xfeff, [StringComparison]::Ordinal)) {
                $text = $text.Substring(1)
            } elseif ($text -match '\p{IsCyrillic}') {
                New-KitIssue $relative 'Для кириллицы нужен UTF-8 с BOM.'
            }

            $errors = $null
            [void][Management.Automation.Language.Parser]::ParseInput($text, [ref]$null, [ref]$errors)
            foreach ($errorInfo in $errors) {
                New-KitIssue "$relative`:$($errorInfo.Extent.StartLineNumber)" "Ошибка синтаксиса PowerShell. $($errorInfo.Message)"
            }
        } catch {
            New-KitIssue $relative "Не удалось прочитать скрипт. Для кириллицы нужен UTF-8 с BOM. $($_.Exception.Message)"
        }
    }
}
