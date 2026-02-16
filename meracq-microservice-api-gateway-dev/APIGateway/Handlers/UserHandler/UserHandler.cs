using ApiGateway.Constants;
using ApiGateway.DataTransferObjects;
using ApiGateway.ResponseManager;
using ApiGateway.Schemas;
using DealNexa.Net.Sdk.Topic.Client.ClientProducer;
using DealNexa.Net.Sdk.Topic.Core;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public class UserHandler : IUserHandler
    {
        private readonly IClientProducer<Event<UserIdentifier>> _userIdentifierProducer;
        private readonly IClientProducer<Event<UserRegistration>> _userRegistrationProducer;
        private readonly IClientProducer<Event<UserAccount>> _userAccountProducer;
        private readonly IClientProducer<Event<UserPassword>> _userPasswordProducer;
        private readonly IResponseManager _responseManager;

        public UserHandler(
            IClientProducer<Event<UserIdentifier>> userIdentifierProducer,
            IClientProducer<Event<UserRegistration>> userRegistrationProducer,
            IClientProducer<Event<UserAccount>> userAccountProducer,
            IClientProducer<Event<UserPassword>> userPasswordProducer,
            IResponseManager responseManager
        )
        {
            this._userIdentifierProducer = userIdentifierProducer;
            this._userRegistrationProducer = userRegistrationProducer;
            this._userAccountProducer = userAccountProducer;
            this._userPasswordProducer = userPasswordProducer;
            this._responseManager = responseManager;
        }

        public async Task<ActionResult<ApiResponse>> HandleRegisterUser(ApiResponse response, UserRegistrationDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<UserRegistration>();

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._userRegistrationProducer.PostEventAsync(UserTopics.USER_REGISTER, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleRegisterUser));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateUser(ApiResponse response, UserAuthorizationClaims claims, UserUpdateDto data, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<UserAccount>();
            data.Adapt(payload);

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._userAccountProducer.PostEventAsync(UserTopics.USER_UPDATE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleUpdateUser));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateUserPassword(ApiResponse response, UserAuthorizationClaims claims, UserPasswordDto data, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<UserPassword>();
            data.Adapt(payload);

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._userPasswordProducer.PostEventAsync(UserTopics.USER_UPDATE_PASSWORD, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleUpdateUserPassword));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleVerifyUser(ApiResponse response, UserAuthorizationClaims claims, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<UserIdentifier>();

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                 e.CorrelationId,
                 TimeSpan.FromSeconds(10),
                 cancellationToken
             );

            await this._userIdentifierProducer.PostEventAsync(UserTopics.USER_VERIFY, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleVerifyUser));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleResetUserPassword(ApiResponse response, UserIdentifierDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<UserIdentifier>();

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                 e.CorrelationId,
                 TimeSpan.FromSeconds(10),
                 cancellationToken
             );

            await this._userIdentifierProducer.PostEventAsync(UserTopics.USER_RESET_PASSWORD, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleResetUserPassword));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }
    }
}
