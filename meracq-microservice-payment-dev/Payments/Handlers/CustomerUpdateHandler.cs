using Payments.Constants;
using Payments.Schemas;
using Payments.Services;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Handlers
{
    [Topic(ConsumerTopics.CUSTOMER_UPDATE)]
    public class CustomerUpdateHandler : TopicHandlerBase<CustomerInfo>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly ICustomerService _customerService;

        public CustomerUpdateHandler(
            ITopicClientApp topicClientApp,
            ICustomerService customerService
        )
        {
            this._topicClientApp = topicClientApp;
            this._customerService = customerService;
        }

        public override async Task Handle(ConsumeResult<string, Event<CustomerInfo>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var updateResponse = await this._customerService.UpdateCustomerEmail(
                data, cancellationToken);

            var gatewayResponse = await updateResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                CustomerUpdateResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
