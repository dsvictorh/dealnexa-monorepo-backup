namespace WebApi.DataTransferObjects
{
    public class FilterUserDealDto
    {
        public int[] DealStatusId { get; set; } = null!;
    }

    public class GetDealOrganizationMemberDto : GetAppUserDto
    {
        public required GetOrganizationRoleDto OrganizationRole { get; set; }
        public required GetOrganizationCompanyRoleDto OrganizationCompanyRole { get; set; }
        public required GetOrganizationTeamDto? OrganizationTeam { get; set; }
    }

    public class GetDealUserDto : GetAppUserDto
    {
        public long DealUserId { get; set; }
    }

    public class InsertDealUserDto
    {
        public int? AppUserId { get; set; }
    }
    public class GetDealDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? SellerName { get; set; }
        public long EvRangeLow { get; set; }
        public long EvRangeHigh { get; set; }
        public long? PotentialEvRangeLow { get; set; }
        public long? PotentialEvRangeHigh { get; set; }
        public long? EstimatedRevenue { get; set; }
        public long? EstimatedEbitda { get; set; }
        public DateOnly TargetCloseDate { get; set; }
        public DateTime CreatedOn { get; set; }
        public GetOrganizationMemberDto OrganizationMember { get; set; } = null!;
        public GetOrganizationCompanyDto OrganizationCompany { get; set; } = null!;
        public GetDealPriorityDto DealPriority { get; set; } = null!;
        public GetDealIndustryDto DealIndustry { get; set; } = null!;
        public GetDealProgressDto DealProgress { get; set; } = null!;
        public GetDealStatusDto DealStatus { get; set; } = null!;
    }

    public class GetUserDealDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public long EvRangeLow { get; set; }
        public DateTime CreatedOn { get; set; }
        public GetOrganizationMemberDto OrganizationMember { get; set; } = null!;
        public GetOrganizationCompanyDto OrganizationCompany { get; set; } = null!;
        public GetDealPriorityDto DealPriority { get; set; } = null!;
        public GetDealProgressDto DealProgress { get; set; } = null!;
        public GetDealStatusDto DealStatus { get; set; } = null!;
    }

    public class GetWorkspaceDealDto : GetDealDto
    {
        public bool IsDealOwner { get; set; }
        public GetOrganizationCompanyRoleDto? OrganizationCompanyRole { get; set; }
        public List<int> DealPemissions { get; set; } = null!;
    }

    public class InsertDealDto
    {
        public string? Name { get; set; }
        public string? SellerName { get; set; }
        public long? EvRangeLow { get; set; }
        public long? EvRangeHigh { get; set; }
        public int? OrganizationMemberId { get; set; }
        public int? OrganizationCompanyId { get; set; }
        public int? DealIndustryId { get; set; }
        public int? DealPriorityId { get; set; }
        public DateOnly? TargetCloseDate { get; set; }
    }

    public class UpdateDealInfoDto
    {
        public string? Name { get; set; }
        public string? SellerName { get; set; }
        public long? EvRangeLow { get; set; }
        public long? EvRangeHigh { get; set; }
        public int? OrganizationMemberId { get; set; }
        public int? DealIndustryId { get; set; }
        public int? DealPriorityId { get; set; }
        public DateOnly? TargetCloseDate { get; set; }
    }

    public class UpdateDealFinancialsDto
    {
        public long? EvRangeLow { get; set; }
        public long? EvRangeHigh { get; set; }
        public long? PotentialEvRangeLow { get; set; }
        public long? PotentialEvRangeHigh { get; set; }
        public long? EstimatedRevenue { get; set; }
        public long? EstimatedEbitda { get; set; }
    }
}
