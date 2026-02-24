using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class PaymentMethodCreate : Schema
    {
        public required int OrganizationId { get; set; }
        public required string Email { get; set; }
        public required string PaymentMethodId { get; set; }
    }
}
