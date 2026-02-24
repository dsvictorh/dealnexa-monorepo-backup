namespace WebApi.DataTransferObjects
{
    public class GetOrganizationCompanyTeamDto
    {
        public int Id { get; set; }
        public GetOrganizationTeamDto OrganizationTeam { get; set; } = null!;

    }

    public class InsertOrganizationCompanyTeamDto
    {
        public int? OrganizationTeamId { get; set; }
    }
}