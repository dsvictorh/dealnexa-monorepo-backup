namespace BusinessLayer.Commands
{
    public class ListUserOrganizations
    {
        public int AppUserId { get; set; }
    }

    public class InsertOrganization
    {
        public required string Name { get; set; }
        public required string Url { get; set; }
        public int AppUserId { get; set; }
    }

    public class UpdateOrganization : AuthorizedCommandsBase
    {
        public required string Name { get; set; }
        public required string Url { get; set; }
    }
}
