using ApiGateway.SchemaInterfaces;
using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class PaymentMethodFilter : Schema, IPaymentCustomer
    {
        public required int CustomerId { get; set; }
    }
}
