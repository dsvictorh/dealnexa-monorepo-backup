namespace WebApi.DataTransferObjects
{
    public class FilterOrganizationCompanyMemberDto : ListPaginatedDto
    {
        public string? Search { get; set; }
    }

    public class GetOrganizationCompanyMemberDto
    {
        public int Id { get; set; }
        public GetOrganizationMemberDto OrganizationMember { get; set; } = null!;
        public GetOrganizationCompanyRoleDto OrganizationCompanyRole { get; set; } = null!;
    }

    public class InsertOrganizationCompanyMemberDto
    {
        public int? OrganizationMemberId { get; set; }
        public int? OrganizationCompanyRoleId { get; set; }
    }

    public class UpdateOrganizationCompanyMemberDto
    {
        public int? OrganizationCompanyRoleId { get; set; }
    }
}
