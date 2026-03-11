namespace BusinessLayer.Results
{
    public class DealTaskResult
    {
        public required long Id { get; set; }
        public required string Name { get; set; }
        public required string? Notes { get; set; }
        public required DateOnly DueDate { get; set; }
        public required AppUserResult? AppUser { get; set; }
        public required DealTaskStatusResult DealTaskStatus { get; set; }
        public required AppUserResult UpdatedByAppUser { get; set; }
        public required DateTime UpdatedOn { get; set; }
    }
}
