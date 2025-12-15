param(
    [string]$FilePath = "Entity/MeracqMonolithDB.cs"
)

$ResolvedPath = Join-Path $PSScriptRoot $FilePath

if (Test-Path $ResolvedPath) {
    (Get-Content $ResolvedPath) |
        ForEach-Object { $_ -replace "public partial class MeracqMonolithDB", "internal partial class MeracqMonolithDB" } |
        Set-Content $ResolvedPath
    Write-Host "DbContext accessibility changed to internal."
} else {
    Write-Host "File not found: $ResolvedPath"
}