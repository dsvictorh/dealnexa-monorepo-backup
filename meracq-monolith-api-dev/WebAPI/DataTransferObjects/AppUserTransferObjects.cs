namespace WebApi.DataTransferObjects
{
    public class GetAppUserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string AuthId { get; set; } = null!;
        public string AuthName { get; set; } = null!;
        public string AuthEmail { get; set; } = null!;
    }

    public class FilterAppUserDto : ListPaginatedDto
    {
        public string? Search { get; set; }
        public int? ExcludedOrganizationId { get; set; }
    }
}
