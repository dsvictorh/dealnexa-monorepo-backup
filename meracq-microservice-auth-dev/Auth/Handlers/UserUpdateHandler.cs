using Auth.Constants;
using Auth.Schemas;
using Auth.Services;
using Auth.Utils;
using Confluent.Kafka;
using DealNexa.Net.Sdk.Topic.Client;
using DealNexa.Net.Sdk.Topic.Client.Attributes;
using DealNexa.Net.Sdk.Topic.Core;
using Mapster;
using System.Net;

namespace Auth.Handlers
{
    [Topic(ConsumerTopics.USER_UPDATE)]
    public class UserUpdateHandler : TopicHandlerBase<UserAccount>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IManagementApiService _managementApiService;

        public UserUpdateHandler(
            ITopicClientApp topicClientApp,
            IManagementApiService managementApiService
        )
        {
            this._topicClientApp = topicClientApp;
            this._managementApiService = managementApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserAccount>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var serviceResponse = await this._managementApiService.UpdateUser(data.Adapt<UserAccount>(), cancellationToken);
            if (serviceResponse.Exception != null && respondToGateway)
            {
                var exception = serviceResponse.Exception;
                var code = exception.ApiError?.Error;
                var statusCode = exception.StatusCode;
                var payload = new GatewayResponse
                {
                    Success = false,
                    Data = code
                };

                payload.Messages.Add(ErrorClientSources.ERROR_CLIENT_SOURCE_KEY, [ErrorClientSources.MANAGEMENT_API_SOURCE]);

                if (code != null
                    && UserUpdateResponses.Codes.TryGetValue(statusCode, out var codes)
                    && codes.TryGetValue(code, out var error))
                {
                    payload.StatusCode = statusCode;
                    payload.Messages.Add(error.key, error.messages);
                }

                var e = Event.ChainCorrelation(correlationId, payload);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
                return;
            }

            if (respondToGateway)
            {
                var payload = new GatewayResponse
                {
                    Data = serviceResponse.Data,
                };

                var e = Event.ChainCorrelation(correlationId, payload);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}

