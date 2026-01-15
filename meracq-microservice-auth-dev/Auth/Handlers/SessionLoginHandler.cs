using Auth.Constants;
using Auth.Models;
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
    [Topic(ConsumerTopics.SESSION_LOGIN)]
    public class SessionLoginHandler : TopicHandlerBase<UserCredentials>
    {
        private readonly ITopicClientApp _topicClientApp;
        private readonly IAuthenticationApiService _authenticationApiService;

        public SessionLoginHandler(
            ITopicClientApp topicClientApp,
            IAuthenticationApiService authenticationApiService
        )
        {
            this._topicClientApp = topicClientApp;
            this._authenticationApiService = authenticationApiService;
        }

        public override async Task Handle(ConsumeResult<string, Event<UserCredentials>> result, CancellationToken cancellationToken)
        {
            var correlationId = result.Message.Value.CorrelationId;
            var respondToGateway = result.Message.Value.RespondToGateway;
            var data = result.Message.Value.Payload;

            var serviceResponse = await this._authenticationApiService.LogIn(data.Adapt<UserCredentials>(), cancellationToken);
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

                payload.Messages.Add(ErrorClientSources.ERROR_CLIENT_SOURCE_KEY, [ErrorClientSources.AUTHENTICATION_API_SOURCE]);

                if (code != null)
                {
                    if (SessionLoginResponses.Codes.TryGetValue(statusCode, out var codes)
                        && codes.TryGetValue(code, out var error))
                    {
                        var message = exception.ApiError?.Message;
                        payload.StatusCode = statusCode;
                        payload.Messages.Add(error.key, error.messages
                            ?? (!string.IsNullOrWhiteSpace(message) ? [message] : []));
                    }
                    else if (SessionLoginResponses.Followups.Contains(code))
                    {
                        payload.StatusCode = HttpStatusCode.OK;
                        payload.Data = new FollowupDto
                        {
                            Code = code,
                            Metadata = exception.ApiError?.ExtraData
                        };
                    }
                }

                var e = Event.ChainCorrelation(correlationId, payload);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
                return;
            }

            if (respondToGateway)
            {
                var payload = new GatewayResponse
                {
                    Data = serviceResponse.Data
                };

                var e = Event.ChainCorrelation(correlationId, payload);
                await this._topicClientApp.PostEventAsync(ProducerTopics.GATEWAY_RESPOND, e);
            }
        }
    }
}
