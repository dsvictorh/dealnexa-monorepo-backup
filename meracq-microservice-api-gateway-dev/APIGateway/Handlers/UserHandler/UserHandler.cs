using APIGateway.Constants;
using APIGateway.DataTransferObjects;
using APIGateway.ResponseManager;
using APIGateway.Schemas;
using DealNexa.Net.Sdk.Topic.Client.ClientProducer;
using DealNexa.Net.Sdk.Topic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace APIGateway.Handlers
{
    public class UserHandler : IUserHandler
    {
        private readonly IClientProducer<Event<UserIdentifier>> _userIdentifierProducer;
        private readonly IClientProducer<Event<UserRegistration>> _userRegistrationProducer;
        private readonly IClientProducer<Event<UserAccount>> _userAccountProducer;
        private readonly IResponseManager _responseManager;

        public UserHandler(
            IClientProducer<Event<UserIdentifier>> userIdentifierProducer,
            IClientProducer<Event<UserRegistration>> userRegistrationProducer,
            IClientProducer<Event<UserAccount>> userAccountProducer,
            IResponseManager responseManager
        )
        {
            this._userIdentifierProducer = userIdentifierProducer;
            this._userRegistrationProducer = userRegistrationProducer;
            this._userAccountProducer = userAccountProducer;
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

        public async Task<ActionResult<ApiResponse>> HandleUpdateUser(ApiResponse response, string userId, UserUpdateDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<UserAccount>();
            payload.UserId = userId;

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

        public async Task<ActionResult<ApiResponse>> HandleVerifyUser(ApiResponse response, string userId, CancellationToken cancellationToken)
        {
            var payload = new UserIdentifier { UserId = userId };
            var e = Event.StartCorrelation(payload, respondToGateway: false);

            await this._userIdentifierProducer.PostEventAsync(UserTopics.USER_VERIFY, e, cancellationToken: cancellationToken);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleResetUserPassword(ApiResponse response, UserIdentifierDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<UserIdentifier>();
            var e = Event.StartCorrelation(payload, respondToGateway: false);

            await this._userIdentifierProducer.PostEventAsync(UserTopics.USER_RESET_PASSWORD, e, cancellationToken: cancellationToken);

            return HttpResponses.Response(response);
        }
    }
}
