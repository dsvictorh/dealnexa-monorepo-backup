namespace BusinessLayer.Commands
{
    public class ListPaginatedAppUsers : PaginationCommandsBase
    {
        public required string? Search { get; set; }
        public required int? ExcludedOrganizationId { get; set; } 
    }

    public class UpdateAppUserInfo
    {
        public required int AppUserId { get; set; }
        public required string AuthName { get; set; }
        public required string AuthEmail { get; set; }
    }

    public class UpdateAppUserUsername
    {
        public required int AppUserId { get; set; }
        public required string Username { get; set; }
    }

    public class GetAppUser
    {
        public required int AppUserId { get; set; }
    }
}
