namespace BusinessLayer.Commands
{
    public class GetOrganizationId
    {
        public required long Id { get; set; }
    }

    public class ListUserOrganizations
    { 
        public required string AuthId { get; set; }
    }

    public class InsertOrganization : AuthUserCommandsBase
    {
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required string InternalUsername { get; set; }
    }

    public class UpdateOrganizationInfo
    {
        public required long Id { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
    }
}
