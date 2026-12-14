$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 3.0
$SourceRoot = Split-Path (Split-Path $PSScriptRoot)
$Checks = [ordered]@{
    PowerShell = 'Скрипты PowerShell'
}
. "$PSScriptRoot/Files.ps1"
. "$PSScriptRoot/Runner.ps1"

$result = Invoke-KitCheck $SourceRoot -All
$result.Report
$failed = $result.ExitCode

$temp = Join-Path ([IO.Path]::GetTempPath()) "kit-$([guid]::NewGuid())"
try {
    foreach ($CurrentCheck in $Checks.Keys) {
        $root = [IO.Directory]::CreateDirectory((Join-Path $temp $CurrentCheck)).FullName
        $result = Invoke-KitGroup "Тесты — $($Checks[$CurrentCheck])" {
            & (Resolve-KitPath $SourceRoot "scripts/kit/tests/$CurrentCheck.Tests.ps1") $root $SourceRoot
        }
        $result.Report
        if ($result.ExitCode) { $failed = $true }
    }
} finally {
    if ([IO.Directory]::Exists($temp)) { Remove-KitTemp $temp }
}
exit [int]$failed
