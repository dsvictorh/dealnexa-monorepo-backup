namespace Payments.Configurations
{
    public class StripeConfig
    {
        public required string SecretKey { get; init; }
        public required string WebhookSecret { get; init; }
    }
}
