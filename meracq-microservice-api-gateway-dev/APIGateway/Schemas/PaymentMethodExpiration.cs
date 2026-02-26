using ApiGateway.SchemaInterfaces;
using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class PaymentMethodExpiration : Schema, IPaymentCustomer
    {
        public required long ExpMonth { get; set; }
        public required long ExpYear { get; set; }
        public required string PaymentMethodId { get; set; }
        public required int CustomerId { get; set; }
    }
}
