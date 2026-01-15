using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Schemas
{
    public class MfaInfo : Schema
    {
        public required string Token { get; set; }
        public string Oob { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
