Scaffold-DbContext "Name=dealnexa-monolith" `
    Npgsql.EntityFrameworkCore.PostgreSQL `
    -Context DealNexaDB `
    -ContextDir Entity `
    -OutputDir Entity\Models `
    -Force `
    -NoPluralize `
    -Project DataLayer `
    -StartupProject WebAPI

& "$PSScriptRoot\FixContextToInternal.ps1"
