using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class PaymentMethodDelete : Schema
    {
        public required int OrganizationId { get; set; }
        public required string PaymentMethodId { get; set; }
    }
}
