using Meracq.Net.Sdk.Auth;

namespace BusinessLayer.Results
{
    public class OrganizationResult : Result
    {
        public required long Id { get; set; }
        public required string Name { get; set; }
        public required string Url { get; set; }
        public required string AuthId { get; set; }
        public required int ActiveSeats { get; set; }
        public required int InactiveSeats { get; set; }
        public required DateTime CreatedAt { get; set; }
        public required OrganizationRoles? OrganizationRole { get; set; }
    }
}
