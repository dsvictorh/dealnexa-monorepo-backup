using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class UserPassword : Schema
    {
        public required string UserId { get; set; }
        public required string Password { get; set; }
    }
}
