namespace BusinessLayer.Commands
{
    public class InsertOrganizationCompanyMember : AuthorizeCommand
    {
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationCompanyRoleId { get; set; }
        public required int OrganizationCompanyId { get; set; }

    }

    public class UpdateOrganizationCompanyMember : AuthorizeCommand
    {
        public required int OrganizationCompanyRoleId { get; set; }
        public required int OrganizationCompanyMemberId { get; set; }
    }

    public class DeleteOrganizationCompanyMember : AuthorizeCommand
    {
        public required int OrganizationCompanyMemberId { get; set; }
    }
}
