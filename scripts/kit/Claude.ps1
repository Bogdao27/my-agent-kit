# Only run reviewed kit code. Hash UTF-8 without BOM after converting CRLF to LF.
function Read-KitLinkScript($Root) {
    $text = (Read-KitText $Root '.claude/hooks/link-skills.ps1').Replace("`r`n", "`n")
    $errors = $null
    [void][Management.Automation.Language.Parser]::ParseInput($text, [ref]$null, [ref]$errors)
    if ($errors.Count) { throw 'Ошибка синтаксиса PowerShell. Тест подключения не запущен.' }

    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        $hash = [BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($text))).Replace('-', '')
    } finally {
        $sha.Dispose()
    }
    if ($hash -ne 'F94279B94EE320A81C37E3D7023A2B457371158A895BC64B1D6B4E48E5220A67') {
        throw 'SHA-256 отличается от проверенной версии. Тест подключения не запущен. Обновляй эталон в scripts/kit/Claude.ps1 только после ревью скрипта.'
    }
    $text
}
