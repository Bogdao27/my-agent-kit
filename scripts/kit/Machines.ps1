. (Resolve-KitPath $SourceRoot 'scripts/kit/Json.ps1')

function Get-KitMachines($Root) {
    $registry = Read-KitJson $Root 'config/machines.json'
    if ($registry -isnot [Collections.IDictionary] -or $registry['machines'] -isnot [Collections.IDictionary]) {
        throw 'Поле machines должно быть объектом JSON.'
    }
    $registry['machines']
}
