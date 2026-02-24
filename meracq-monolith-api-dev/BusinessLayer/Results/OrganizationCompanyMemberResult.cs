namespace BusinessLayer.Results
{
    public class OrganizationCompanyMemberResult
    {
        public required int Id { get; set; }
        public required OrganizationMemberResult OrganizationMember { get; set; }
        public required OrganizationCompanyRoleResult OrganizationCompanyRole { get; set; }
    }
}
