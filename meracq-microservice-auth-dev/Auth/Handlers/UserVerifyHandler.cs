using Auth.Schemas;
using Auth.Services;
using Auth.Utils;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Handlers
{
    [Topic(ConsumerTopics.USER_VERIFY)]
    public class UserVerifyHandler : TopicHandlerBase<UserIdentifier>
    {
        private readonly IManagementApiService _managementApiService;
        private readonly ITopicClientApp _topicClientApp;

        public UserVerifyHandler(
            IManagementApiService managementApiService,
            ITopicClientApp topicClientApp)
        {
            this._managementApiService = managementApiService;
            this._topicClientApp = topicClientApp;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserIdentifier>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var serviceResponse = await this._managementApiService.SendVerifyEmail(data, cancellationToken);
            var gatewayResponse = await serviceResponse.ToGatewayResponse(
                correlationId,
                respondToGateway);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
