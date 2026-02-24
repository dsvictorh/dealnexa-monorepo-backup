using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class PaymentMethodReplace : Schema
    {
        public required int OrganizationId { get; set; }
        public required string OldPaymentMethodId { get; set; }
        public required string NewPaymentMethodId { get; set; }
    }
}
