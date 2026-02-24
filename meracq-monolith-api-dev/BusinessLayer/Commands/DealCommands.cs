namespace BusinessLayer.Commands
{
    public class ListUserDeals
    {
        public required int[] DealStatusId { get; set; }
        public required int OrganizationId { get; set; }
        public required int AppUserId { get; set; }
    }

    public class GetWorkspaceDeal : AuthorizedCommandsBase
    {
        public required int AppUserId { get; set; }
        public required int DealId { get; set; }
    }

    public class InsertDeal : AuthorizedCommandsBase
    {
        public required long DealId { get; set; }
        public required string Name { get; set; }
        public required string? SellerName { get; set; }
        public required long EvRangeLow { get; set; }
        public required long EvRangeHigh { get; set; }
        public required int OrganizationMemberId { get; set; }
        public required int OrganizationCompanyId { get; set; }
        public required int DealIndustryId { get; set; }
        public required int DealPriorityId { get; set; }
        public required DateTime TargetCloseDate { get; set; }
    }

    public class UpdateDealInfo : AuthorizedCommandsBase
    {
        public required long DealId { get; set; }
        public required string Name { get; set; }
        public required string? SellerName { get; set; }
        public required long EvRangeLow { get; set; }
        public required long EvRangeHigh { get; set; }
        public required int OrganizationMemberId { get; set; }
        public required int DealIndustryId { get; set; }
        public required int DealPriorityId { get; set; }
        public required DateTime TargetCloseDate { get; set; }
    }
}