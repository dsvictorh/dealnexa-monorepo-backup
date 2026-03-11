using BusinessLayer.Results;

namespace WebApi.DataTransferObjects
{

    public class GetDealTaskDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string Notes { get; set; } = null!;
        public DateOnly DueDate { get; set; }
        public GetAppUserDto AppUser { get; set; } = null!;
        public GetDealTaskStatusDto DealTaskStatus { get; set; } = null!;
        public GetAppUserDto? UpdatedByAppUser { get; set; } = null!;
        public DateTime UpdatedOn { get; set; }
    }
    public class InsertUpdateDealTaskDto
    {
        public string? Name { get; set; }
        public string? Notes { get; set; }
        public DateOnly? DueDate { get; set; }
        public int? AppUserId { get; set; }
        public int? DealTaskStatusId { get; set; }
    }
}
