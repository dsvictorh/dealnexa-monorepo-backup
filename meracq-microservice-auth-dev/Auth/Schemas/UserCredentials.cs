using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Schemas
{
    public class UserCredentials : Schema
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
