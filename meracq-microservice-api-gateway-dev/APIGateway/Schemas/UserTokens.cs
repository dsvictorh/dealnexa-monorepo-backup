using DealNexa.Net.Sdk.Topic.Core;

namespace APIGateway.Schemas
{
    public class UserTokens : Schema
    {
        public required string RefreshToken { get; set; }
    }
}
