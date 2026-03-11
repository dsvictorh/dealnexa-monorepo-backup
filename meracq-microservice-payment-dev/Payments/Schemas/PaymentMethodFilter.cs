using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class PaymentMethodFilter : Schema
    {
        public required int CustomerId { get; set; }
    }
}
