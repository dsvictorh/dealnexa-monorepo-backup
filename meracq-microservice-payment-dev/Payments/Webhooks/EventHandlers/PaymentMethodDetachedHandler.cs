using Microsoft.Extensions.Logging;
using Stripe;

namespace Payments.Webhooks.EventHandlers
{
    public class PaymentMethodDetachedHandler : IWebhookEventHandler
    {
        public string EventType => EventTypes.PaymentMethodDetached;

        private readonly ILogger<PaymentMethodDetachedHandler> _logger;

        public PaymentMethodDetachedHandler(ILogger<PaymentMethodDetachedHandler> logger)
        {
            this._logger = logger;
        }

        public Task HandleAsync(global::Stripe.Event stripeEvent, CancellationToken cancellationToken)
        {
            var paymentMethod = stripeEvent.Data.Object as PaymentMethod;
            if (paymentMethod == null) return Task.CompletedTask;

            this._logger.LogInformation("PaymentMethod detached: {PaymentMethodId}", paymentMethod.Id);

            return Task.CompletedTask;
        }
    }
}
