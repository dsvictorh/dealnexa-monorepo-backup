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
    public class OrganizationPaymentMethodHandler : IOrganizationPaymentMethodHandler
    {
        private readonly IClientProducer<Event<PaymentMethodRegistration>> _paymentMethodRegistrationProducer;
        private readonly IClientProducer<Event<PaymentMethodFilter>> _paymentMethodListProducer;
        private readonly IClientProducer<Event<PaymentMethodIdentifier>> _paymentMethodIdentifierProducer;
        private readonly IClientProducer<Event<PaymentMethodReplacement>> _paymentMethodReplacementProducer;
        private readonly IClientProducer<Event<PaymentMethodExpiration>> _paymentMethodExpirationProducer;
        private readonly IResponseManager _responseManager;

        public OrganizationPaymentMethodHandler(
            IClientProducer<Event<PaymentMethodRegistration>> paymentMethodCreateProducer,
            IClientProducer<Event<PaymentMethodFilter>> paymentMethodListProducer,
            IClientProducer<Event<PaymentMethodIdentifier>> paymentMethodDeleteProducer,
            IClientProducer<Event<PaymentMethodReplacement>> paymentMethodReplaceProducer,
            IClientProducer<Event<PaymentMethodExpiration>> paymentMethodEditProducer,
            IResponseManager responseManager
        )
        {
            this._paymentMethodRegistrationProducer = paymentMethodCreateProducer;
            this._paymentMethodListProducer = paymentMethodListProducer;
            this._paymentMethodIdentifierProducer = paymentMethodDeleteProducer;
            this._paymentMethodReplacementProducer = paymentMethodReplaceProducer;
            this._paymentMethodExpirationProducer = paymentMethodEditProducer;
            this._responseManager = responseManager;
        }

        public async Task<ActionResult<ApiResponse>> HandleListPaymentMethods(ApiResponse response, UserAuthorizationClaims claims, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<PaymentMethodFilter>();

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodListProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_LIST, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleListPaymentMethods));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleCreatePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, PaymentMethodRegistrationDto data, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<PaymentMethodRegistration>();
            data.Adapt(payload);

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodRegistrationProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_CREATE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleCreatePaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleSetDefaultPaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<PaymentMethodIdentifier>();
            payload.PaymentMethodId = paymentMethodId;

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodIdentifierProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_DEFAULT, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleSetDefaultPaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleReplacePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodReplacementDto data, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<PaymentMethodReplacement>();
            data.Adapt(payload);
            payload.PaymentMethodId = paymentMethodId;

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodReplacementProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_REPLACE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleReplacePaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleEditPaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodExpirationDto data, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<PaymentMethodExpiration>();
            data.Adapt(payload);
            payload.PaymentMethodId = paymentMethodId;

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodExpirationProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_EDIT, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleEditPaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleDeletePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<PaymentMethodIdentifier>();
            payload.PaymentMethodId = paymentMethodId;

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodIdentifierProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_DELETE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleDeletePaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }
    }
}
