namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationTeam : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required int? ExcludedCompanyId { get; set; }
        public required int OrganizationId { get; set; }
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

    public class UpdateOrganizationTeam : AuthorizedCommandsBase
    {

        public required string Name { get; set; }
        public required int OrganizationTeamId { get; set; }
    }

    public class DeleteOrganizationTeam : AuthorizedCommandsBase
    {
        public required int OrganizationTeamId { get; set; }
    }
}
