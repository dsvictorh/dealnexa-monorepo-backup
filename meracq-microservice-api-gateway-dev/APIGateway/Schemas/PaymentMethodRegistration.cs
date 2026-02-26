using ApiGateway.SchemaInterfaces;
using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class PaymentMethodRegistration : Schema, IPaymentCustomer
    {
        public required string Email { get; set; }
        public required string PaymentMethodId { get; set; }
        public required int CustomerId { get; set; }
    }
}
