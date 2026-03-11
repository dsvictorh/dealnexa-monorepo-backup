using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class WebhookPaymentMethod : Schema
    {
        public required string Json { get; set; }
        public required string Signature { get; set; }
    }
}
