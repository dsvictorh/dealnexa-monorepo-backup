namespace BusinessLayer.Results
{
    public class DealResult
    {
        public required long Id { get; set; }
        public required string Name { get; set; }
        public required string? SellerName { get; set; }
        public required long EvRangeLow { get; set; }
        public required long EvRangeHigh { get; set; }
        public required long? PotentialEvRangeLow { get; set; }
        public required long? PotentialEvRangeHigh { get; set; }
        public required long? EstimatedRevenue { get; set; }
        public required long? EstimatedEbitda { get; set; }
        public required DateOnly TargetCloseDate { get; set; }
        public required DateTime CreatedOn { get; set; }
        public required OrganizationMemberResult OrganizationMember { get; set; }
        public required OrganizationCompanyResult OrganizationCompany { get; set; }
        public required DealPriorityResult DealPriority { get; set; }
        public required DealIndustryResult DealIndustry { get; set; }
        public required DealProgressResult DealProgress { get; set; }
        public required DealStatusResult DealStatus { get; set; }
    }
}
