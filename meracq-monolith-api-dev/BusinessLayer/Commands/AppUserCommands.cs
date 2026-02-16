namespace BusinessLayer.Commands
{
    public class ListPaginatedAppUsers : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required int? ExcludedOrganizationId { get; set; } 
    }
}
