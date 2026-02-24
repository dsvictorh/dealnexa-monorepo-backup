namespace WebApi.DataTransferObjects
{
    public class GetOrganizationTeamMemberDto
    {
        public int Id { get; set; }
        public GetOrganizationCompanyRoleDto OrganizationCompanyRole { get; set; } = null!;
        public GetOrganizationMemberDto OrganizationMember { get; set; } = null!;
    }

    public class InsertOrganizationTeamMemberDto
    {
        public int? OrganizationMemberId { get; set; }
        public int? OrganizationCompanyRoleId { get; set; }
    }

    public class UpdateOrganizationTeamMemberDto
    {
        public int? OrganizationCompanyRoleId { get; set; }
    }
}