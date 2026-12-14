# Human-in-the-loop reproduction loop for the diagnosing-bugs skill.
# Windows PowerShell 5.1, no modules beyond the built-in ones.
#
# 1. Copy this file to a temporary folder outside the repository.
# 2. Edit the steps between the markers below, in the user's language.
#    Save the copy as UTF-8 with BOM when it contains Cyrillic.
# 3. Start the copy in a new window, where the user answers the prompts:
#      Start-Process powershell.exe -Wait -ArgumentList '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', '"<copy>"'
# 4. Read the NAME=VALUE lines from the result file, hitl-loop-result.txt
#    next to the copy unless -ResultPath names another file. Each run deletes
#    the old result first and writes the new one as UTF-8 with BOM, so
#    Get-Content reads it as is. No file means the run did not finish.
#
# Helpers:
#   Invoke-Step '<instruction>'             show the instruction, wait for Enter
#   Read-Observation NAME '<question>'      show the question, record the answer
#
# Answers are shown and stored as plain text, so record observations only and
# leave signing in to the user as a step.

param(
    [string]$ResultPath = (Join-Path $PSScriptRoot 'hitl-loop-result.txt')
)

$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $ResultPath) { Remove-Item -LiteralPath $ResultPath -Force }
$observations = [ordered]@{}

function Invoke-Step([string]$Instruction) {
    Write-Host "`n>>> $Instruction"
    [void](Read-Host '    Нажми Enter, когда будет готово')
}

function Read-Observation([string]$Name, [string]$Question) {
    Write-Host "`n>>> $Question"
    $observations[$Name] = Read-Host '    Ответ'
}

# --- edit below ---------------------------------------------------------

Invoke-Step 'Открой приложение по адресу http://localhost:3000 и войди.'

Read-Observation 'ERRORED' 'Нажми кнопку «Экспорт». Появилась ошибка? (да/нет)'

Read-Observation 'ERROR_MSG' 'Вставь текст ошибки или напиши «нет».'

# --- edit above ---------------------------------------------------------

$lines = @(foreach ($name in $observations.Keys) { "$name=$($observations[$name])" })
Write-Host "`n--- Captured ---"
$lines | ForEach-Object { Write-Host $_ }
[IO.File]::WriteAllLines($ResultPath, [string[]]$lines, [Text.UTF8Encoding]::new($true))
Write-Host "`nОтветы сохранены: $ResultPath"
