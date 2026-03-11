using Payments.Constants;
using Payments.Schemas;
using Payments.Services;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Handlers
{
    [Topic(ConsumerTopics.PAYMENT_METHOD_CREATE)]
    public class PaymentMethodCreateHandler : TopicHandlerBase<PaymentMethodRegistration>
    {
        private readonly ICustomerService _customerService;
        private readonly IPaymentService _paymentService;
        private readonly ITopicClientApp _topicClientApp;

        public PaymentMethodCreateHandler(
            ICustomerService customerService,
            IPaymentService paymentService,
            ITopicClientApp topicClientApp
        )
        {
            this._topicClientApp = topicClientApp;
            this._customerService = customerService;
            this._paymentService = paymentService;
        }

        public override async Task Handle(ConsumeResult<string, Event<PaymentMethodRegistration>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var customerResponse = await this._customerService.FindCustomer(
                data.CustomerId, cancellationToken);

            var gatewayResponse = await customerResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                PaymentMethodCreateResponses.MessageCodes);

            if (gatewayResponse == null)
            {
                return;
            }

            if (customerResponse.Data == null)
            {
                gatewayResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                gatewayResponse.Success = false;
                gatewayResponse.Messages.Add(Messages.GLOBAL_ERROR_KEY,
                    ["A billing customer must be created before adding payment methods"]);

                var notFoundEvent = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, notFoundEvent);
                return;
            }

            if (!gatewayResponse.Success)
            {
                var errorEvent = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, errorEvent);
                return;
            }

            var customerData = customerResponse.Data!;

            var methodResponse = await this._paymentService.AttachPaymentMethod(
                customerData.Id,
                data.PaymentMethodId,
                cancellationToken);

            gatewayResponse = await methodResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                PaymentMethodCreateResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
