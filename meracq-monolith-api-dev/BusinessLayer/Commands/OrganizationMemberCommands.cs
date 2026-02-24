namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationMembers : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required bool? IsSuspended { get; set; }
        public required int? ExcludedCompanyId { get; set; }
        //TODO: Esteban add ExcludedOrganizationTeamId here and modify the logic to allow for this optional filter just like I did with company
        //looking into OrganizationTeamMember table instead of CompanyMember
        public required int OrganizationId { get; set; }
    }

    public class GetOrganizationMember
    {
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class InsertOrganizationMember
    {
        public required int AppUserId { get; set; }
        public required int OrganizationRoleId { get; set; }
        public required int OrganizationId { get; set; }

    }

    public class UpdateOrganizationMember : AuthorizedCommandsBase
    {
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationRoleId { get; set; }
        public required bool IsSuspended { get; set; }
    }

    public class DeleteOrganizationMember : AuthorizedCommandsBase
    {
        public required int OrganizationMemberId { get; set; }
    }
}
