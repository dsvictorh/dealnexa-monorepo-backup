namespace WebApi.DataTransferObjects
{
    public class FilterOrganizationMemberDto : ListPaginatedDto
    {
        public string? Search { get; set; }
        public bool? IsSuspended { get; set; }
        public int? ExcludedCompanyId { get; set; }
    }

    public class GetOrganizationMemberDto
    {
        public int Id { get; set; }
        public GetAppUserDto AppUser { get; set; } = null!;
        public GetOrganizationRoleDto OrganizationRole { get; set; } = null!;
        public bool IsSuspended { get; set; }
    }

    public class InsertOrganizationMemberDto
    {
        public int? AppUserId { get; set; }
        public int? OrganizationRoleId { get; set; }
    }

    public class UpdateOrganizationMemberDto
    {
        public int? OrganizationRoleId { get; set; }
        public bool? IsSuspended { get; set; }
    }
}
