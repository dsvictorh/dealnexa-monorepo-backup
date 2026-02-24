using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class PaymentMethodEdit : Schema
    {
        public required int OrganizationId { get; set; }
        public required string PaymentMethodId { get; set; }
        public required long ExpMonth { get; set; }
        public required long ExpYear { get; set; }
    }
}
