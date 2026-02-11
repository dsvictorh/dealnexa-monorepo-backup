using Meracq.Net.Sdk.Auth;

namespace WebApi.DataTransferObjects
{
    public class GetOrganizationDTO
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string AuthId { get; set; } = null!;
        public int ActiveSeats { get; set; }
        public int InactiveSeats { get; set; }
        public DateTime CreatedAt { get; set; }
        public required OrganizationRoles OrganizationRole { get; set; }
    }

    public class InsertUpdateOrganizationDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? InternalUsername { get; set; }
    }
}
