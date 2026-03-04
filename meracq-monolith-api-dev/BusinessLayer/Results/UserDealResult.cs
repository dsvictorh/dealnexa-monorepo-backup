namespace BusinessLayer.Results
{
    public class UserDealResult
    {
        public required long Id { get; set; }
        public required string Name { get; set; }
        public required long EvRangeLow { get; set; }
        public required DateTime CreatedOn { get; set; }
        public required OrganizationMemberResult OrganizationMember { get; set; }
        public required OrganizationCompanyResult OrganizationCompany { get; set; }
        public required DealPriorityResult DealPriority { get; set; }
        public required DealProgressResult DealProgress { get; set; }
        public required DealStatusResult DealStatus { get; set; }
    }
}
