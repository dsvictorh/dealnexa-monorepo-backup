using Stripe;

namespace Payments.Agents
{
    public interface IStripeClientAgent
    {
        CustomerService CustomerService { get; }
        PaymentMethodService PaymentMethodService { get; }
        PaymentIntentService PaymentIntentService { get; }
        SubscriptionService SubscriptionService { get; }
        string WebhookSecret { get; }
    }
}
