namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationTeam : PaginationCommandsBase
    {
        public required int OrganizationId { get; set; }
        public required string? Search { get; set; }
    }

    public class InsertOrganizationTeam
    {
        public required string Name { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class UpdateOrganizationTeam 
    {
        public required int OrganizationTeamId { get; set; }
        public required string Name { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class DeleteOrganizationTeam
    {
        public required int OrganizationTeamId { get; set; }
        public required int OrganizationId { get; set; }
    }
}
