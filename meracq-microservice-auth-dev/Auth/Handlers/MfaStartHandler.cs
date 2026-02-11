using Auth.Constants;
using Auth.Schemas;
using Auth.Services;
using Auth.Utils;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;

namespace Auth.Handlers
{
    [Topic(ConsumerTopics.MFA_START)]
    public class MfaStartHandler : TopicHandlerBase<MfaInfo>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IAuthenticationApiService _authenticationApiService;

        public MfaStartHandler(
            ITopicClientApp topicClientApp,
            IAuthenticationApiService authenticationApiService
        )
        {
            this._topicClientApp = topicClientApp;
            this._authenticationApiService = authenticationApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<MfaInfo>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var serviceResponse = await this._authenticationApiService.StartMfa(data, cancellationToken);
            var gatewayResponse = await serviceResponse.ToGatewayResponse(
                correlationId,
                respondToGateway,
                SessionLoginResponses.MessageCodes,
                SessionLoginResponses.Followups);

            if (gatewayResponse != null)
            {
                var e = Event.ChainCorrelation(correlationId, gatewayResponse);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
