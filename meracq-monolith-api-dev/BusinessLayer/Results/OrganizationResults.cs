using Meracq.Net.Sdk.Auth;

namespace BusinessLayer.Results
{
    public class UserOrganizationResult : Result
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required int AppUserId { get; set; }
        public required OrganizationRoles? OrganizationRole { get; set; }
    }
}
