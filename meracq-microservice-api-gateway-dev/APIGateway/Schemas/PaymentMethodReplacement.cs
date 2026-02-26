using ApiGateway.SchemaInterfaces;
using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class PaymentMethodReplacement : Schema, IPaymentCustomer
    {
        public required string NewPaymentMethodId { get; set; }
        public required string PaymentMethodId { get; set; }
        public required int CustomerId { get; set; }
    }
}
