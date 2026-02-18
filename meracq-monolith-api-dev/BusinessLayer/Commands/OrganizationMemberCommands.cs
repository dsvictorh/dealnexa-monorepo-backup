namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationMembers : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required int OrganizationId { get; set; }
    }

    public class InsertOrganizationMember
    {
        public required int AppUserId { get; set; }
        public required int OrganizationId { get; set; }
        public required int OrganizationRoleId { get; set; }
    }

    public class UpdateOrganizationMember : OrganizationAdminCommandsBase
    { 
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationId { get; set; }
        public required int OrganizationRoleId { get; set; }
        public required bool IsSuspended { get; set; }
    }

    public class DeleteOrganizationMember : OrganizationAdminCommandsBase
    { 
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationId { get; set; }
    }
}
