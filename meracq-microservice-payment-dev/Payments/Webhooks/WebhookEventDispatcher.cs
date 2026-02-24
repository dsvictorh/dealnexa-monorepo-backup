using Microsoft.Extensions.Logging;

namespace Payments.Webhooks
{
    public class WebhookEventDispatcher
    {
        private readonly Dictionary<string, IWebhookEventHandler> _handlers;
        private readonly ILogger<WebhookEventDispatcher> _logger;

        public WebhookEventDispatcher(
            IEnumerable<IWebhookEventHandler> handlers,
            ILogger<WebhookEventDispatcher> logger
        )
        {
            this._handlers = handlers.ToDictionary(h => h.EventType, h => h);
            this._logger = logger;
        }

        public async Task DispatchAsync(global::Stripe.Event stripeEvent, CancellationToken cancellationToken)
        {
            if (this._handlers.TryGetValue(stripeEvent.Type, out var handler))
            {
                this._logger.LogInformation("Dispatching webhook event {EventType} to {Handler}",
                    stripeEvent.Type, handler.GetType().Name);
                await handler.HandleAsync(stripeEvent, cancellationToken);
            }
            else
            {
                this._logger.LogInformation("Unhandled webhook event type: {EventType}", stripeEvent.Type);
            }
        }
    }
}
