namespace BusinessLayer.Results
{
    public class OrganizationTeamMemberResult
    {
        public required int Id { get; set; }
        public required OrganizationCompanyRoleResult OrganizationCompanyRole { get; set; }
        public required OrganizationMemberResult OrganizationMember { get; set; }
    }
}