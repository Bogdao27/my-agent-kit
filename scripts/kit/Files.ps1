function Test-KitExcluded($Path) {
    if ($Path -match '(^|/)(\.git|\.scratch|\.vs|\.idea|\.claude/skills|settings\.local\.json)(/|$)') { return $true }
    # Case and skill names are not build or data directories.
    $relative = $Path -replace '^cases/[^/]+(/|$)', '' -replace '^\.agents/skills/[^/]+(/|$)', ''
    $relative -match '(^|/)(node_modules|bin|obj|build|dist|out|artifacts|AppData|UserData)(/|$)'
}

function Resolve-KitPath($Root, [string]$Path, [switch]$Exact) {
    if ([IO.Path]::IsPathRooted($Path) -or $Path -match '[:*?]') { throw "Нужен относительный путь. $Path" }

    $parts = [Collections.Generic.List[string]]::new()
    foreach ($part in $Path -split '[/\\]') {
        if (!$part -or $part -eq '.') { continue }
        if ($part -eq '..') {
            if (!$parts.Count) { throw "Путь за пределами репозитория. $Path" }
            $parts.RemoveAt($parts.Count - 1)
        } else {
            $parts.Add($part)
        }
    }
    if (Test-KitExcluded ($parts -join '/')) { throw "Путь исключён из проверки. $Path" }

    $item = [IO.DirectoryInfo]::new($Root)
    foreach ($part in $parts) {
        # Match actual names to reject short aliases and Win32 path normalization.
        $found = $null
        if ($item -is [IO.DirectoryInfo]) {
            foreach ($child in $item.GetFileSystemInfos($part)) {
                if ([string]::Equals($child.Name, $part, [StringComparison]::OrdinalIgnoreCase)) {
                    $found = $child
                    break
                }
            }
        }
        if (!$found) { throw "Путь не найден. $Path" }
        if ($Exact -and !$found.Name.Equals($part)) { throw "Неверный регистр в пути $Path. Ожидается $($found.Name)." }
        if ($found.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Переход по ссылке запрещён. $Path" }
        $item = $found
    }
    $item.FullName
}

function Read-KitText($Root, $Path) {
    [IO.File]::ReadAllText((Resolve-KitPath $Root $Path), [Text.UTF8Encoding]::new($false, $true))
}

function Get-KitChildren($Root, [string]$Path, [switch]$Recurse, [switch]$Directory, [switch]$File) {
    $folder = [IO.DirectoryInfo]::new((Resolve-KitPath $Root $Path))
    $offset = [IO.DirectoryInfo]::new($Root).FullName.TrimEnd('\').Length + 1
    foreach ($item in $folder.GetFileSystemInfos()) {
        $relative = $item.FullName.Substring($offset).Replace('\', '/')
        if ((Test-KitExcluded $relative) -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) { continue }
        if ($item -is [IO.DirectoryInfo]) {
            if (!$File) { $relative }
            if ($Recurse) { Get-KitChildren $Root $relative -Recurse -Directory:$Directory -File:$File }
        } elseif (!$Directory) { $relative }
    }
}

function Get-KitCases($Root) {
    if ((Get-KitChildren $Root '' -Directory) -contains 'cases') {
        Get-KitChildren $Root 'cases' -Directory
    }
}

# Directory.Delete(path, true) can fail on junctions in Windows PowerShell.
function Remove-KitTemp([IO.DirectoryInfo]$Folder) {
    if (!($Folder.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        foreach ($child in $Folder.GetFileSystemInfos()) {
            if ($child -is [IO.DirectoryInfo]) { Remove-KitTemp $child }
            else { $child.Delete() }
        }
    }
    $Folder.Delete()
}
