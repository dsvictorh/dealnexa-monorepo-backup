using DealNexa.Net.Sdk.Topic.Core;

namespace APIGateway.Schemas
{
    public class UserRegistration : Schema
    {
        public required string Email { get; set; }
        public required string FullName { get; set; }
        public required string Password { get; set; }
    }
}
