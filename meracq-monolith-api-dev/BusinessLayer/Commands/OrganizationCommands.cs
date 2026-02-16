namespace BusinessLayer.Commands
{
    public class ListUserOrganizations
    { 
        public required int AppUserId { get; set; }
    }

    public class InsertOrganization
    {
        public required int AppUserId { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
    }

    public class UpdateOrganizationInfo
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
    }
}
