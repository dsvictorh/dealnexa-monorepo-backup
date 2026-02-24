namespace BusinessLayer.Commands
{
    public class ListOrganizationCompanyTeams
    {
        public required int OrganizationCompanyId { get; set; }
    }

    public class InsertOrganizationCompanyTeam
    {
        public required int OrganizationTeamId { get; set; }
        public required int OrganizationCompanyId { get; set; }
    }

    public class DeleteOrganizationCompanyTeam : AuthorizedCommandsBase
    {
        public required int OrganizationCompanyTeamId { get; set; }
    }
}
