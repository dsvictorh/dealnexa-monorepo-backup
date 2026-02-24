Scaffold-DbContext "Host=localhost; Database=meracq; Username=postgres; Password=postgres" `
    Npgsql.EntityFrameworkCore.PostgreSQL `
    -Context MeracqOrganizationAuthDb `
    -ContextDir Database `
    -OutputDir Database\Entities `
    -Force `
    -NoPluralize `
    -NoOnConfiguring `
    -Project Meracq.Net.Sdk.Auth `
    -Tables app_user,organization_company,organization_company_team,organization_company_member,deal,deal_user,deal_user_permission,deal_permission,organization,organization_member,organization_team_member
