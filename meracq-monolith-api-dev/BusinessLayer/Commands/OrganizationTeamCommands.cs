namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationTeam : ListAuthorizedPaginatedCommand
    {
        public required int? ExcludedCompanyId { get; set; }
    }

    public class GetOrganizationTeam
    {
        public required int OrganizationTeamId { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class InsertOrganizationTeam
    {
        public required string Name { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class UpdateOrganizationTeam : AuthorizeCommand
    {

        public required string Name { get; set; }
        public required int OrganizationTeamId { get; set; }
    }

    public class DeleteOrganizationTeam : AuthorizeCommand
    {
        public required int OrganizationTeamId { get; set; }
    }
}
