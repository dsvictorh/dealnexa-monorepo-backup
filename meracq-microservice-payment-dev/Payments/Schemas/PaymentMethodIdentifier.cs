using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class PaymentMethodIdentifier : Schema
    {
        public required string PaymentMethodId { get; set; }
        public required int CustomerId { get; set; }
    }
}
