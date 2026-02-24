namespace BusinessLayer.Commands
{
    public class InsertOrganizationCompanyTeam : AuthorizeCommand
    {
        public required int OrganizationTeamId { get; set; }
        public required int OrganizationCompanyId { get; set; }
    }

    public class DeleteOrganizationCompanyTeam : AuthorizeCommand
    {
        public required int OrganizationCompanyTeamId { get; set; }
    }
}
