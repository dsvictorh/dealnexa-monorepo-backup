namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationCompanyMembers : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required int OrganizationCompanyId { get; set; }
    }

    public class InsertOrganizationCompanyMember
    {
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationCompanyRoleId { get; set; }
        public required int OrganizationCompanyId { get; set; }

    }

    public class UpdateOrganizationCompanyMember : AuthorizedCommandsBase
    {
        public required int OrganizationCompanyRoleId { get; set; }
        public required int OrganizationCompanyMemberId { get; set; }
    }

    public class DeleteOrganizationCompanyMember : AuthorizedCommandsBase
    {
        public required int OrganizationCompanyMemberId { get; set; }
    }
}
