$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 3.0
$SourceRoot = Split-Path (Split-Path $PSScriptRoot)
$Checks = [ordered]@{
    Machines = 'Машины'
    Cases = 'Кейсы'
    Documents = 'Документы'
    Skills = 'Skills'
    Claude = 'Claude'
    PowerShell = 'Скрипты PowerShell'
}
. "$PSScriptRoot/Files.ps1"
. "$PSScriptRoot/Runner.ps1"

$result = Invoke-KitCheck $SourceRoot -All
$result.Report
$failed = $result.ExitCode

$temp = Join-Path ([IO.Path]::GetTempPath()) "kit-$([guid]::NewGuid())"
try {
    $tests = $Checks + @{ All = 'Все группы' }
    foreach ($CurrentCheck in $tests.Keys) {
        $result = Invoke-KitGroup "Тесты — $($tests[$CurrentCheck])" {
            $root = [IO.Directory]::CreateDirectory((Join-Path $temp $CurrentCheck)).FullName
            & (Resolve-KitPath $SourceRoot "scripts/kit/tests/$CurrentCheck.Tests.ps1") $root $SourceRoot
        }
        $result.Report
        if ($result.ExitCode) { $failed = $true }
    }
} finally {
    try {
        if ([IO.Directory]::Exists($temp)) { Remove-KitTemp $temp }
    } catch {
        "Не удалось удалить временный каталог $temp. $($_.Exception.Message)"
        $failed = $true
    }
}
exit [int]$failed
