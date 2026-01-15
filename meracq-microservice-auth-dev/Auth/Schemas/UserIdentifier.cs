using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Schemas
{
    public class UserIdentifier : Schema
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
    }
}
