Scaffold-DbContext "Name=meracq-monolith-db" `
    Npgsql.EntityFrameworkCore.PostgreSQL `
    -Context MeracqMonolithDB `
    -ContextDir Entity `
    -OutputDir Entity\Models `
    -Force `
    -NoPluralize `
    -Project DataLayer `
    -StartupProject WebAPI

& "$PSScriptRoot\FixContextToInternal.ps1"
