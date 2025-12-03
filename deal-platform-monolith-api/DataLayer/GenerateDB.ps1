Scaffold-DbContext "Name=deal-platform-monolith" `
    Npgsql.EntityFrameworkCore.PostgreSQL `
    -Context DealPlatformMonolithDB `
    -ContextDir Entity `
    -OutputDir Entity\Models `
    -Force `
    -NoPluralize `
    -Project DataLayer `
    -StartupProject WebAPI

& "$PSScriptRoot\FixContextToInternal.ps1"
