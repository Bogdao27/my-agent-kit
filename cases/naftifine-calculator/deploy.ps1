# Deploys the naftifine calculator (ADR-0004): offline restore, build, tests, framework-dependent publish without a RID,
# copy into the program folder and a desktop shortcut. It never writes catalog.json, which is user data.
# Keep this file UTF-8 with BOM: Windows PowerShell 5.1 reads a BOM-less script as ANSI and garbles the Cyrillic.
#
#   powershell -ExecutionPolicy Bypass -File cases\naftifine-calculator\deploy.ps1
#
# The parameters exist for trial runs into a scratch folder; a real deploy uses the defaults.
[CmdletBinding()]
param(
    [string]$TargetDir = (Join-Path $env:USERPROFILE 'НафтифинКалькулятор'),
    [string]$ShortcutDir = [Environment]::GetFolderPath('Desktop')
)

$ErrorActionPreference = 'Stop'

$ShortcutName = 'Калькулятор навесок'
$ExeName = 'NaftifineCalculator.exe'
$CatalogName = 'catalog.json'
$Solution = Join-Path $PSScriptRoot 'NaftifineCalculator.slnx'
$AppProject = Join-Path $PSScriptRoot 'src\NaftifineCalculator.App\NaftifineCalculator.App.csproj'
$Staging = Join-Path $PSScriptRoot 'src\NaftifineCalculator.App\bin\deploy-staging'
$PackageCache = Join-Path $env:USERPROFILE '.nuget\packages'

function Write-Step([string]$Text) { Write-Host "==> $Text" -ForegroundColor Cyan }

function Stop-Deploy([string]$Text) {
    Write-Host $Text -ForegroundColor Red
    exit 1
}

function Invoke-Dotnet([string]$FailureText, [string[]]$Arguments) {
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { Stop-Deploy $FailureText }
}

function Get-RunningCalculator {
    $exePath = Join-Path $TargetDir $ExeName
    Get-Process -Name ([IO.Path]::GetFileNameWithoutExtension($ExeName)) -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -and ($_.Path -ieq $exePath) }
}

function Test-FileLocked([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) { return $false }
    try {
        $stream = [IO.File]::Open($Path, 'Open', 'ReadWrite', 'None')
        $stream.Dispose()
        return $false
    }
    catch [IO.IOException] { return $true }
}

function Confirm-Retry([string]$CancelText) {
    $answer = Read-Host 'Нажмите Enter, чтобы проверить снова, или введите q для отмены'
    if ($answer -eq 'q') { Stop-Deploy $CancelText }
}

# Returns once the calculator in the target folder is closed and none of the files to be replaced is locked.
function Wait-ForCalculatorClosed([string[]]$TargetFiles) {
    while ($true) {
        $running = @(Get-RunningCalculator)
        $locked = @($TargetFiles | Where-Object { Test-FileLocked $_ })
        if ($running.Count -eq 0 -and $locked.Count -eq 0) { return }

        if ($running.Count -gt 0) {
            Write-Host "Калькулятор навесок запущен из $TargetDir. Закройте его." -ForegroundColor Yellow
        }
        else {
            Write-Host 'Эти файлы программы заняты другим процессом:' -ForegroundColor Yellow
            $locked | ForEach-Object { Write-Host "  $_" -ForegroundColor Yellow }
        }
        Confirm-Retry 'Развёртывание отменено. Программа в папке не изменена.'
    }
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Stop-Deploy 'Не найден dotnet. Ожидается .NET SDK в C:\tools\dotnet и dotnet в PATH.'
}

Write-Step 'Восстановление пакетов из локального кэша'
Invoke-Dotnet 'Восстановление пакетов не удалось.' @('restore', $Solution, '--source', $PackageCache)

Write-Step 'Сборка'
Invoke-Dotnet 'Сборка не удалась. Программа в папке не изменена.' @('build', $Solution, '-c', 'Release', '--no-restore')

Write-Step 'Тесты'
Invoke-Dotnet 'Тесты не прошли. Программа в папке не изменена.' @('test', $Solution, '-c', 'Release', '--no-build')

Write-Step 'Публикация (зависит от установленного .NET, без RID)'
if (Test-Path -LiteralPath $Staging) { Remove-Item -LiteralPath $Staging -Recurse -Force }
Invoke-Dotnet 'Публикация не удалась. Программа в папке не изменена.' @('publish', $AppProject, '-c', 'Release', '--no-build', '-o', $Staging)

# The published output never carries the catalog; this guard keeps it that way if that ever changes.
$relativeNames = @(Get-ChildItem -LiteralPath $Staging -Recurse -File |
    Where-Object { $_.Name -ine $CatalogName } |
    ForEach-Object { $_.FullName.Substring($Staging.Length + 1) })
$targetFiles = @($relativeNames | ForEach-Object { Join-Path $TargetDir $_ })

Write-Step "Копирование в $TargetDir"
New-Item -ItemType Directory -Path $TargetDir -Force | Out-Null
while ($true) {
    Wait-ForCalculatorClosed $targetFiles
    try {
        foreach ($name in $relativeNames) {
            $destination = Join-Path $TargetDir $name
            New-Item -ItemType Directory -Path (Split-Path $destination) -Force | Out-Null
            Copy-Item -LiteralPath (Join-Path $Staging $name) -Destination $destination -Force
        }
        break
    }
    catch {
        # The calculator was started mid-copy, or a file is otherwise busy: every file is copied again on retry.
        Write-Host "Не удалось скопировать: $($_.Exception.Message)" -ForegroundColor Yellow
        Confirm-Retry 'Развёртывание прервано на середине: часть файлов обновлена. Запустите скрипт снова.'
    }
}
Remove-Item -LiteralPath $Staging -Recurse -Force

Write-Step "Ярлык «$ShortcutName»"
New-Item -ItemType Directory -Path $ShortcutDir -Force | Out-Null
$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut((Join-Path $ShortcutDir "$ShortcutName.lnk"))
$shortcut.TargetPath = Join-Path $TargetDir $ExeName
$shortcut.WorkingDirectory = $TargetDir
$shortcut.Description = $ShortcutName
$shortcut.Save()

$catalog = Join-Path $TargetDir $CatalogName
if (Test-Path -LiteralPath $catalog) {
    Write-Host "Справочник $catalog оставлен как был." -ForegroundColor Green
}
else {
    Write-Host 'Справочника ещё нет: программа создаст его из начального списка при первом запуске.' -ForegroundColor Green
}
Write-Host "Готово. Программа в $TargetDir, ярлык «$ShortcutName» в $ShortcutDir." -ForegroundColor Green
