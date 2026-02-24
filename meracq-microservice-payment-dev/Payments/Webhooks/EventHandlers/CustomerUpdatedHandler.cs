using Microsoft.Extensions.Logging;
using Stripe;

namespace Payments.Webhooks.EventHandlers
{
    public class CustomerUpdatedHandler : IWebhookEventHandler
    {
        public string EventType => EventTypes.CustomerUpdated;

        private readonly ILogger<CustomerUpdatedHandler> _logger;

        public CustomerUpdatedHandler(ILogger<CustomerUpdatedHandler> logger)
        {
            this._logger = logger;
        }

        public Task HandleAsync(global::Stripe.Event stripeEvent, CancellationToken cancellationToken)
        {
            var customer = stripeEvent.Data.Object as Customer;
            if (customer == null) return Task.CompletedTask;

            this._logger.LogInformation("Customer updated: {CustomerId}", customer.Id);

            return Task.CompletedTask;
        }
    }
}
