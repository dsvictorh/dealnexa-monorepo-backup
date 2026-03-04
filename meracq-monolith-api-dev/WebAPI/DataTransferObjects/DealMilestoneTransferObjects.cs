using BusinessLayer.Results;

namespace WebApi.DataTransferObjects
{

    public class GetDealMilestoneDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string Notes { get; set; } = null!;
        public DateOnly DueDate { get; set; }
        public GetDealMilestoneStatusDto DealMilestoneStatus { get; set; } = null!;
        public GetAppUserDto UpdateByAppUser { get; set; } = null!;
        public DateTime UpdatedOn { get; set; }
    }
    public class InsertUpdateDealMilestoneDto
    {
        public string? Name { get; set; }
        public string? Notes { get; set; }
        public DateOnly? DueDate { get; set; }
        public int? DealMilestoneStatusId { get; set; }
    }
}
