namespace BusinessLayer.Commands
{
    public class ListUserOrganizations
    { 
        public required int AppUserId { get; set; }
    }

    public class InsertOrganization
    {
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required int AppUserId { get; set; }
    }

    public class UpdateOrganization
    {
        public required int OrganizationId { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
    }
}
