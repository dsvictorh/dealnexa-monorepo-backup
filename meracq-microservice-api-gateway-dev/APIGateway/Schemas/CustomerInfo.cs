using ApiGateway.SchemaInterfaces;
using DealNexa.Net.Sdk.Topic.Core;

namespace ApiGateway.Schemas
{
    public class CustomerInfo : Schema, IPaymentCustomer
    {
        public required string Email { get; set; }
        public required int CustomerId { get; set; }
    }
}
