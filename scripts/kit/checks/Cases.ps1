param($Root)

. (Resolve-KitPath $SourceRoot 'scripts/kit/Machines.ps1')

function Test-KitRequiredDocument($Path) {
    try {
        $file = Resolve-KitPath $Root $Path -Exact
        [IO.File]::OpenRead($file).Dispose()
    } catch {
        New-KitIssue $Path "Нужен доступный документ. $($_.Exception.Message)"
    }
}

Test-KitRequiredDocument 'GLOSSARY.md'
if ((Get-KitChildren $Root '' -Directory) -notcontains 'cases') { return }

try {
    $machines = Get-KitMachines $Root
} catch {
    $machines = $null
    New-KitIssue 'config/machines.json' "Не удалось сверить назначения кейсов с реестром. $($_.Exception.Message)"
}
foreach ($case in Get-KitChildren $Root 'cases' -Directory) {
    foreach ($document in 'AGENTS.md', 'CLAUDE.md', 'GLOSSARY.md') {
        Test-KitRequiredDocument "$case/$document"
    }

    $path = "$case/case.json"
    try {
        $assignment = Read-KitJson $Root $path
    } catch {
        New-KitIssue $path $_.Exception.Message
        continue
    }
    if ($assignment -isnot [Collections.IDictionary] -or $assignment['machine'] -isnot [string] -or
        [string]::IsNullOrWhiteSpace($assignment['machine'])) {
        New-KitIssue $path 'Ожидается объект JSON с полем machine, содержащим непустую строку.'
        continue
    }
    $machine = $assignment['machine']
    if ($null -ne $machines -and !$machines.Contains($machine)) {
        New-KitIssue $path "В поле machine указано «$machine». Ожидается имя машины из config/machines.json."
    }
}
