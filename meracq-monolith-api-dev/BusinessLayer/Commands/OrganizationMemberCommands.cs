namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationMembers : ListAuthorizedPaginatedCommand
    {
        public required bool? IsSuspended { get; set; }
        public required int? ExcludedCompanyId { get; set; }
        public required int? ExcludedOrganizationTeamId { get; set; }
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

    public class UpdateOrganizationMember : AuthorizeCommand
    {
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationRoleId { get; set; }
        public required bool IsSuspended { get; set; }
    }

    public class DeleteOrganizationMember : AuthorizeCommand
    {
        public required int OrganizationMemberId { get; set; }
    }
}
