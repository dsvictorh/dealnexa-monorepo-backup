namespace WebApi.DataTransferObjects
{
    public class FilterAppUserDto : FilterPaginatedDto
    {
        public int? ExcludedOrganizationId { get; set; }
        public long? ExcludedDealId { get; set; }
    }

    public class GetAppUserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string AuthId { get; set; } = null!;
        public string AuthName { get; set; } = null!;
        public string AuthEmail { get; set; } = null!;
    }

    public class UpdateAppUserUsernameDto
    {
        public string Username { get; set; } = null!;
    }
}
