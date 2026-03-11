using BusinessLayer.Results;

namespace BusinessLayer.Commands
{
    public class InsertDealTask : AuthorizeCommand
    {
        public required string Name { get; set; }
        public required string? Notes { get; set; }
        public required DateOnly DueDate { get; set; }
        public required int? AppUserId { get; set; }
        public required int DealTaskStatusId { get; set; }
    }

    public class UpdateDealTask : AuthorizeCommand
    {
        public required long DealTaskId { get; set; }
        public required string Name { get; set; }
        public required string? Notes { get; set; }
        public required DateOnly DueDate { get; set; }
        public required int? AppUserId { get; set; }
        public required int DealTaskStatusId { get; set; }
    }

    public class DeleteDealTask : AuthorizeCommand
    {
        public required long DealTaskId { get; set; }
    }
}