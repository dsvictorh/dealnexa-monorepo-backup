using BusinessLayer.Results;

namespace BusinessLayer.Commands
{
    public class InsertDealMilestone : AuthorizeCommand
    {
        public required string Name { get; set; }
        public required string? Notes { get; set; }
        public required DateOnly DueDate { get; set; }
        public required int DealMilestoneStatusId { get; set; }
    }

    public class UpdateDealMilestone : AuthorizeCommand
    {
        public required long DealMilestoneId { get; set; }
        public required string Name { get; set; }
        public required string? Notes { get; set; }
        public required DateOnly DueDate { get; set; }
        public required int DealMilestoneStatusId { get; set; }
    }

    public class DeleteDealMilestone : AuthorizeCommand
    {
        public required long DealMilestoneId { get; set; }
    }
}