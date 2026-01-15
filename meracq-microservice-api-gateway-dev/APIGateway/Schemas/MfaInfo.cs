using DealNexa.Net.Sdk.Topic.Core;

namespace APIGateway.Schemas
{
    public class MfaInfo : Schema
    {
        public required string Token { get; set; }
        public string? Oob { get; set; }
        public string? Code { get; set; }
    }
}
