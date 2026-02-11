Scaffold-DbContext "Name=MeracqMonolithDb" `
    Npgsql.EntityFrameworkCore.PostgreSQL `
    -Context MeracqMonolithDb `
    -ContextDir Database `
    -OutputDir Database\Entities `
    -Force `
    -NoPluralize `
    -Project DataLayer `
    -StartupProject WebApi `
    -Schemas public
