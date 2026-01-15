using Auth.Models;
using DealNexa.Net.Sdk.Topic.Core;
using System.Text.Json.Serialization;

namespace Auth.Schemas
{
    public class UserAccount : Schema
    {
        public required string UserId { get; set; }
        public required string Email { get; set; }
        public required string FullName { get; set; }
        public required bool EmailVerified { get; set; }
        public required bool Blocked { get; set;}
        public required UserMetadata UserMetadata { get; set; }
    }

    public class UserMetadata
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
