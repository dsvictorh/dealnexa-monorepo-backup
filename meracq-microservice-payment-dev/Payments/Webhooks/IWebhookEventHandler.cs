namespace Payments.Webhooks
{
    public interface IWebhookEventHandler
    {
        string EventType { get; }
        Task HandleAsync(global::Stripe.Event stripeEvent, CancellationToken cancellationToken);
    }
}
