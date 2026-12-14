function New-KitIssue($Path, $Message, [switch]$Warning) {
    [pscustomobject]@{ Path = $Path; Message = $Message; Warning = $Warning.IsPresent }
}

function Invoke-KitGroup($Title, [scriptblock]$Action) {
    $lines = @()
    $code = 0
    try {
        & $Action | ForEach-Object {
            $level = if ($_.Warning) { 'Предупреждение' } else { $code = 1; 'Ошибка' }
            $lines += "$level $($_.Path) — $($_.Message)"
        }
    } catch {
        $lines += "Не удалось выполнить проверку. $($_.Exception.Message)"
        $code = 1
    }
    if (!$lines) { $lines += 'ОК' }
    [pscustomobject]@{
        ExitCode = $code
        Report = "$Title — " + ($lines -join "`n")
    }
}

function Invoke-KitCheck($Root, [switch]$All) {
    $names = if ($All) { $Checks.Keys } else { $CurrentCheck }
    $groups = foreach ($name in $names) {
        Invoke-KitGroup $Checks[$name] {
            & (Resolve-KitPath $SourceRoot "scripts/kit/checks/$name.ps1") $Root
        }
    }
    [pscustomobject]@{
        ExitCode = [int]($groups.ExitCode -contains 1)
        Report = $groups.Report -join "`n"
    }
}

function Write-KitFixture($Root, $Path, $Text, [switch]$Bom) {
    $file = Join-Path $Root $Path
    [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($file))
    [IO.File]::WriteAllText($file, $Text, [Text.UTF8Encoding]::new($Bom))
}

function Assert-KitFixtureError($Root, $Path, $Text, $Expected) {
    Write-KitFixture $Root $Path $Text
    $result = Invoke-KitCheck $Root
    if (!$result.ExitCode -or $result.Report -notmatch $Expected) {
        throw "Ожидалась ошибка «$Expected». $($result.Report)"
    }
}
