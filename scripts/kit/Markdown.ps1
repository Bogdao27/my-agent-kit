function Get-KitMarkdownLine([string]$Text) {
    $number = 0
    $closingFence = $null
    $listOffsets = [Collections.Generic.Stack[int]]::new()
    $listOffsets.Push(0)
    $listQuoted = $false
    foreach ($line in $Text -split '\r?\n') {
        $number++
        $body = $line -replace '^(?: {0,3}> ?)+', ''
        $quoted = $body -ne $line
        if ($closingFence -and $inQuote -and !$quoted) { $closingFence = $null }
        if ($closingFence) {
            if ($quoted -eq $inQuote -and $body -match $closingFence) { $closingFence = $null }
            continue
        }
        # Code indentation starts at the current list item's content column.
        if ($body -notmatch '\S') { continue }
        $indent = $body.Length - $body.TrimStart(' ').Length
        while ($listOffsets.Count -gt 1 -and ($listQuoted -ne $quoted -or $indent -lt $listOffsets.Peek())) {
            [void]$listOffsets.Pop()
        }
        $body = $body.Substring($listOffsets.Peek())
        if ($body -match '^ {0,3}(?:[-+*]|\d+[.)])(?: {1,4}(?=\S)| )') {
            $listQuoted = $quoted
            $listOffsets.Push($listOffsets.Peek() + $Matches[0].Length)
            $body = $body.Substring($Matches[0].Length)
        }
        if ($body -match '^ {0,3}(`{3,}|~{3,})') {
            $fence = $Matches[1]
            $inQuote = $quoted
            $closingFence = '^ {0,' + ($listOffsets.Peek() + 3) + '}' + $fence[0] + '{' + $fence.Length + ',}\s*$'
            continue
        }
        if ($body -match '^(    |\t)') { continue }
        $plain = $line -replace '(?<!`)(`+)(?!`).+?(?<!`)\1(?!`)', ' '
        [pscustomobject]@{ Number = $number; Text = $plain }
    }
}

function Get-KitMarkdownLink([string]$Text) {
    foreach ($line in Get-KitMarkdownLine $Text) {
        $pattern = '\[[^\]]*\]\(\s*((?:[^()]|\([^()]*\))+?)\s*\)'
        foreach ($link in [regex]::Matches($line.Text, $pattern)) {
            $target = $link.Groups[1].Value -replace '\s+("[^"]*"|''[^'']*'')$', ''
            if ($target -match '^<([^<>]+)>$') { $target = $Matches[1] }
            $path = [uri]::UnescapeDataString(($target -split '#', 2)[0])
            if (!$path -or $path -match '^[a-z][a-z0-9+.-]*:|^[/\\]|[<>{}]') { continue }
            [pscustomobject]@{ Line = $line.Number; Target = $target; Path = $path }
        }
    }
}
