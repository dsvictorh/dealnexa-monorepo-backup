using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class UserTokens : Schema
    {
        public required string RefreshToken { get; set; }
    }
}
