namespace BusinessLayer.Commands
{
    public class ListUserDeals : AuthorizeCommand
    {
        public required int[] DealStatusId { get; set; }
    }

    public class ListPaginatedDealUsers : ListAuthorizedPaginatedCommand
    {
        public required long DealId { get; set; }
    }

    public class InsertDealUser : AuthorizeCommand
    {
        public required long DealId { get; set; }
        public required int AppUserId { get; set; }
    }

    public class DeleteDealUser : AuthorizeCommand
    {
        public required long DealId { get; set; }
        public required long DealUserId { get; set; }
    }
    public class GetWorkspaceDeal : AuthorizeCommand
    {
        public required int AppUserId { get; set; }
        public required long DealId { get; set; }
    }

    public class InsertDeal : AuthorizeCommand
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
        public required DateOnly TargetCloseDate { get; set; }
    }

    public class UpdateDealInfo : AuthorizeCommand
    {
        public required long DealId { get; set; }
        public required string Name { get; set; }
        public required string? SellerName { get; set; }
        public required long EvRangeLow { get; set; }
        public required long EvRangeHigh { get; set; }
        public required int OrganizationMemberId { get; set; }
        public required int DealIndustryId { get; set; }
        public required int DealPriorityId { get; set; }
        public required DateOnly TargetCloseDate { get; set; }
    }

    public class UpdateDealFinancials : AuthorizeCommand
    {
        public required long DealId { get; set; }
        public required long EvRangeLow { get; set; }
        public required long EvRangeHigh { get; set; }
        public required long? PotentialEvRangeLow { get; set; }
        public required long? PotentialEvRangeHigh { get; set; }
        public required long? EstimatedRevenue { get; set; }
        public required long? EstimatedEbitda { get; set; }
    }

    public class TransitionDeal : AuthorizeCommand
    {
        public required long DealId { get; set; }
    }
}