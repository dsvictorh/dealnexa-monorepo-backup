using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Schemas
{
    public class UserTokens : Schema
    {
        public required string RefreshToken { get; set; }
    }
}
