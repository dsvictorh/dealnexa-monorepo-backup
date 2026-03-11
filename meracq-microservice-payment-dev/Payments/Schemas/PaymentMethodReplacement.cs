using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class PaymentMethodReplacement : Schema
    {
        public required string NewPaymentMethodId { get; set; }
        public required string PaymentMethodId { get; set; }
        public required int CustomerId { get; set; }
    }
}
