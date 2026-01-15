using System.Text.Json.Serialization;

namespace Auth.Models
{
    public class UserAccountDto
    {
        public required string Email { get; set; }
        public required string FullName { get; set; }
        public required bool EmailVerified { get; set; }
        public required bool Blocked { get; set; }
        public required UserMetadataDto UserMetadata { get; set; }
    }

    public class UserMetadataDto
    {
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("state_province")]
        public string? StateProvince { get; set; }

        [JsonPropertyName("zip")]
        public string? Zip { get; set; }

        [JsonPropertyName("address_1")]
        public string? Address1 { get; set; }

        [JsonPropertyName("address_2")]
        public string? Address2 { get; set; }
    }
}
