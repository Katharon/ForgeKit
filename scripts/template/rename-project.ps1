param(
    [Parameter(Mandatory=$true)]
    [string]$NewProjectName
)

$OldName = "Project"

Get-ChildItem -Recurse -File |
    Where-Object { $_.FullName -notmatch "\\.git\\" -and $_.FullName -notmatch "node_modules" -and $_.FullName -notmatch "\\.next" } |
    ForEach-Object {
        (Get-Content $_.FullName -Raw).Replace($OldName, $NewProjectName) | Set-Content $_.FullName
    }

Get-ChildItem -Recurse |
    Where-Object { $_.Name -like "*$OldName*" } |
    Sort-Object FullName -Descending |
    ForEach-Object {
        Rename-Item $_.FullName $_.Name.Replace($OldName, $NewProjectName)
    }
