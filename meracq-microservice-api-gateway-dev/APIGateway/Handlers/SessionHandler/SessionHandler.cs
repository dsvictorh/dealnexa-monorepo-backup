using ApiGateway.Constants;
using ApiGateway.DataTransferObjects;
using ApiGateway.ResponseManager;
using ApiGateway.Schemas;
using DealNexa.Net.Sdk.Topic.Client.ClientProducer;
using DealNexa.Net.Sdk.Topic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public class SessionHandler : ISessionHandler
    {
        private readonly IClientProducer<Event<UserCredentials>> _userCredentialsProducer;
        private readonly IClientProducer<Event<UserTokens>> _userTokensProducer;
        private readonly IClientProducer<Event<MfaInfo>> _mfaInfoProducer;
        private readonly IResponseManager _responseManager;

        public SessionHandler(
            IClientProducer<Event<UserCredentials>> userCredentialsProducer,
            IClientProducer<Event<UserTokens>> userTokensProducer,
            IClientProducer<Event<MfaInfo>> mfaInfoProducer,
            IResponseManager responseManager
        )
        {
            this._userCredentialsProducer = userCredentialsProducer;
            this._userTokensProducer = userTokensProducer;
            this._mfaInfoProducer = mfaInfoProducer;
            this._responseManager = responseManager;

        }

        public async Task<ActionResult<ApiResponse>> HandleLogIn(ApiResponse response, UserCredentialsDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<UserCredentials>();

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._userCredentialsProducer.PostEventAsync(UserTopics.SESSION_LOGIN, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleLogIn));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleStartMfa(ApiResponse response, string token, CancellationToken cancellationToken)
        {
            var payload = new MfaInfo
            {
                Token = token
            };

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._mfaInfoProducer.PostEventAsync(UserTopics.MFA_START, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleStartMfa));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleCompleteMfa(ApiResponse response, string token, MfaInfoDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<MfaInfo>();
            payload.Token = token;

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._mfaInfoProducer.PostEventAsync(UserTopics.MFA_COMPLETE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleCompleteMfa));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleRefreshSession(ApiResponse response, string token, CancellationToken cancellationToken)
        {
            var payload = new UserTokens
            {
                RefreshToken = token
            };

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._userTokensProducer.PostEventAsync(UserTopics.SESSION_REFRESH, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleRefreshSession));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }
    }
}
