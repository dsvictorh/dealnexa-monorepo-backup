using System.Text.Json.Serialization;

namespace APIGateway.Utils
{
    public class Claims
    {
        public required string UserId { get; init; }
        public required string Email { get; init; }
        public required bool EmailVerified { get; init; }
        public required Dictionary<string, ClaimsOrganization> Organizations { get; init; }
    }

    public class ClaimsOrganization
    {
        [JsonPropertyName("owner_id")]
        public required string OwnerId { get; init; }

        [JsonPropertyName("permissions")]
        public required string[] Permissions { get; init; }

        [JsonPropertyName("roles")]
        public required string[] Roles { get; init; }
    }
}
