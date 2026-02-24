using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class WebhookReceive : Schema
    {
        public required string Json { get; set; }
        public required string Signature { get; set; }
    }
}
