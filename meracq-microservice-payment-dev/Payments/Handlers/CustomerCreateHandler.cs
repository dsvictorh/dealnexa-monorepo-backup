using Payments.Constants;
using Payments.Schemas;
using Payments.Services;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Payments.Handlers
{
    [Topic(ConsumerTopics.CUSTOMER_CREATE)]
    public class CustomerCreateHandler : TopicHandlerBase<CustomerInfo>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly ICustomerService _customerService;

        public CustomerCreateHandler(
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

            var createResponse = await this._customerService.CreateCustomer(
                data, cancellationToken);

            var gatewayResponse = await createResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                CustomerCreateResponses.MessageCodes);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
