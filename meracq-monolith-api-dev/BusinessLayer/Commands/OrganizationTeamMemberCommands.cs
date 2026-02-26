namespace BusinessLayer.Commands
{
    public class ListPaginatedOrganizationTeamMembers : ListAuthorizedPaginatedCommand
    {
        public required int OrganizationTeamId { get; set; }
    }

    public class InsertOrganizationTeamMember: AuthorizeCommand
    {
        public required int OrganizationCompanyRoleId { get; set; }
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationTeamId { get; set; }
    }

    public class UpdateOrganizationTeamMember : AuthorizeCommand
    {

        public required int OrganizationCompanyRoleId { get; set; }
        public required int OrganizationTeamMemberId { get; set; }
        public required int OrganizationTeamId { get; set; }
    }

    public class DeleteOrganizationTeamMember : AuthorizeCommand
    {
        public required int OrganizationTeamMemberId { get; set; }
        public required int OrganizationTeamId { get; set; }
    }
}