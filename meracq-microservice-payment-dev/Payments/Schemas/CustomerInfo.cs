using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Schemas
{
    public class CustomerInfo : Schema
    {
        public required string Email { get; set; }
        public required int CustomerId { get; set; }
    }
}
