using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payments.Configurations;
using Stripe;

namespace Payments.Agents
{
    public class StripeClientAgent : IStripeClientAgent
    {
        public CustomerService CustomerService { get; }
        public PaymentMethodService PaymentMethodService { get; }
        public PaymentIntentService PaymentIntentService { get; }
        public SubscriptionService SubscriptionService { get; }
        public string WebhookSecret { get; }

        public StripeClientAgent(
            ILogger<StripeClientAgent> logger,
            IOptions<StripeConfig> stripeConfig
        )
        {
            var config = stripeConfig.Value;

            StripeConfiguration.ApiKey = config.SecretKey;
            this.WebhookSecret = config.WebhookSecret;

            this.CustomerService = new CustomerService();
            this.PaymentMethodService = new PaymentMethodService();
            this.PaymentIntentService = new PaymentIntentService();
            this.SubscriptionService = new SubscriptionService();

            logger.LogInformation("StripeClientAgent initialized.");
        }
    }
}
