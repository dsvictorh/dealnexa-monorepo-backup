namespace Payments.Models
{
    public class PaymentMethodData
    {
        public required string StripePaymentMethodId { get; set; }
        public required string Type { get; set; }
        public string? Last4 { get; set; }
        public string? Brand { get; set; }
        public long? ExpMonth { get; set; }
        public long? ExpYear { get; set; }
        public required bool IsDefault { get; set; }
    }
}
