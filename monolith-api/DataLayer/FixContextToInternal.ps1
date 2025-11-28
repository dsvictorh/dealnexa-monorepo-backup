param(
    [string]$FilePath = "Entity/DealNexaDB.cs"
)

$ResolvedPath = Join-Path $PSScriptRoot $FilePath

if (Test-Path $ResolvedPath) {
    (Get-Content $ResolvedPath) |
        ForEach-Object { $_ -replace "public partial class DealNexaDB", "internal partial class DealNexaDB" } |
        Set-Content $ResolvedPath
    Write-Host "DbContext accessibility changed to internal."
} else {
    Write-Host "File not found: $ResolvedPath"
}