namespace BusinessLayer.Results
{
    public class DealMilestoneResult
    {
        public required long Id { get; set; }
        public required string Name { get; set; }
        public required string? Notes { get; set; }
        public required DateOnly DueDate { get; set; }
        public required DealMilestoneStatusResult DealMilestoneStatus { get; set; }
        public required AppUserResult UpdateByAppUser { get; set; }
        public required DateTime UpdatedOn { get; set; }
    }
}
