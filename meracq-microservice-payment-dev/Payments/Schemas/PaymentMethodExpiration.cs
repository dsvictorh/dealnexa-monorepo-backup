using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class PaymentMethodExpiration : Schema
    {
        public required long ExpMonth { get; set; }
        public required long ExpYear { get; set; }
        public required string PaymentMethodId { get; set; }
        public required int CustomerId { get; set; }
    }
}
