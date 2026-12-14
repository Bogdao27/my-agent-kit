# Windows PowerShell 5.1 loses duplicate keys in ConvertFrom-Json.
# Keep JSON member names ordinal and don't let the pipeline unwrap arrays.
function Read-KitJson($Root, $Path) {
    $text = Read-KitText $Root $Path
    $token = [regex]'\G[ \r\n\t]*("(?>[^"\\\x00-\x1f]+|\\(?:["\\/bfnrt]|u[0-9a-fA-F]{4}))*"|true|false|null|-?(?:0|[1-9][0-9]*)(?:\.[0-9]+)?(?:[eE][+-]?[0-9]+)?|[][{}:,]|\z)'
    $reader = @{ Offset = 0; Value = '' }

    function Move-KitJsonToken {
        $match = $token.Match($text, $reader.Offset)
        if (!$match.Success) { throw "Недопустимый символ после позиции $($reader.Offset)." }
        $reader.Offset += $match.Length
        $reader.Value = $match.Groups[1].Value
    }

    function Read-KitJsonString {
        $quoted = $reader.Value
        if (!$quoted.StartsWith('"')) { throw 'Ожидалось имя поля в двойных кавычках.' }
        Move-KitJsonToken
        [regex]::Unescape($quoted.Substring(1, $quoted.Length - 2))
    }

    function Read-KitJsonValue($Depth) {
        if ($Depth -gt 128) { throw 'Превышена глубина вложенности 128.' }
        $value = $reader.Value
        if ($value.StartsWith('"')) { return Read-KitJsonString }
        Move-KitJsonToken
        switch ($value) {
            '{' {
                $obj = [Collections.Specialized.OrderedDictionary]::new([StringComparer]::Ordinal)
                if ($reader.Value -ne '}') {
                    while ($true) {
                        $key = Read-KitJsonString
                        if ($obj.Contains($key)) { throw "Повтор ключа «$key» в одном объекте." }
                        if ($reader.Value -ne ':') { throw 'Ожидалось двоеточие.' }
                        Move-KitJsonToken
                        $obj[$key] = Read-KitJsonValue ($Depth + 1)
                        if ($reader.Value -ne ',') { break }
                        Move-KitJsonToken
                    }
                }
                if ($reader.Value -ne '}') { throw 'Ожидалась закрывающая фигурная скобка.' }
                Move-KitJsonToken
                return $obj
            }
            '[' {
                $items = [Collections.Generic.List[object]]::new()
                if ($reader.Value -ne ']') {
                    while ($true) {
                        $items.Add((Read-KitJsonValue ($Depth + 1)))
                        if ($reader.Value -ne ',') { break }
                        Move-KitJsonToken
                    }
                }
                if ($reader.Value -ne ']') { throw 'Ожидалась закрывающая квадратная скобка.' }
                Move-KitJsonToken
                return ,$items.ToArray()
            }
            'true' { return $true }
            'false' { return $false }
            'null' { return $null }
            default {
                if ($value -notmatch '^-?[0-9]') { throw 'Ожидалось значение.' }
                return [double]::Parse($value, [Globalization.CultureInfo]::InvariantCulture)
            }
        }
    }

    try {
        Move-KitJsonToken
        $result = Read-KitJsonValue 0
        if ($reader.Value.Length) { throw 'Лишние данные после значения.' }
        return ,$result
    } catch {
        throw "Ошибка JSON в позиции $($reader.Offset). $($_.Exception.Message)"
    }
}
