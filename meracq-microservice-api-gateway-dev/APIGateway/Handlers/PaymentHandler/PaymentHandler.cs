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
    public class PaymentHandler : IPaymentHandler
    {
        private readonly IClientProducer<Event<PaymentMethodCreate>> _paymentMethodCreateProducer;
        private readonly IClientProducer<Event<PaymentMethodList>> _paymentMethodListProducer;
        private readonly IClientProducer<Event<PaymentMethodDelete>> _paymentMethodDeleteProducer;
        private readonly IClientProducer<Event<PaymentMethodSetDefault>> _paymentMethodSetDefaultProducer;
        private readonly IClientProducer<Event<PaymentMethodReplace>> _paymentMethodReplaceProducer;
        private readonly IClientProducer<Event<PaymentMethodEdit>> _paymentMethodEditProducer;
        private readonly IClientProducer<Event<WebhookReceive>> _webhookReceiveProducer;
        private readonly IResponseManager _responseManager;

        public PaymentHandler(
            IClientProducer<Event<PaymentMethodCreate>> paymentMethodCreateProducer,
            IClientProducer<Event<PaymentMethodList>> paymentMethodListProducer,
            IClientProducer<Event<PaymentMethodDelete>> paymentMethodDeleteProducer,
            IClientProducer<Event<PaymentMethodSetDefault>> paymentMethodSetDefaultProducer,
            IClientProducer<Event<PaymentMethodReplace>> paymentMethodReplaceProducer,
            IClientProducer<Event<PaymentMethodEdit>> paymentMethodEditProducer,
            IClientProducer<Event<WebhookReceive>> webhookReceiveProducer,
            IResponseManager responseManager
        )
        {
            this._paymentMethodCreateProducer = paymentMethodCreateProducer;
            this._paymentMethodListProducer = paymentMethodListProducer;
            this._paymentMethodDeleteProducer = paymentMethodDeleteProducer;
            this._paymentMethodSetDefaultProducer = paymentMethodSetDefaultProducer;
            this._paymentMethodReplaceProducer = paymentMethodReplaceProducer;
            this._paymentMethodEditProducer = paymentMethodEditProducer;
            this._webhookReceiveProducer = webhookReceiveProducer;
            this._responseManager = responseManager;
        }

        public async Task<ActionResult<ApiResponse>> HandleCreatePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, PaymentMethodCreateDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<PaymentMethodCreate>();
            payload.OrganizationId = claims.OrganizationId!.Value;

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodCreateProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_CREATE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleCreatePaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleListPaymentMethods(UserAuthorizationClaims claims, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();

            var payload = new PaymentMethodList
            {
                OrganizationId = claims.OrganizationId!.Value
            };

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

        public async Task<ActionResult<ApiResponse>> HandleDeletePaymentMethod(UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();

            var payload = new PaymentMethodDelete
            {
                OrganizationId = claims.OrganizationId!.Value,
                PaymentMethodId = paymentMethodId
            };

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodDeleteProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_DELETE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleDeletePaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleSetDefaultPaymentMethod(UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();

            var payload = new PaymentMethodSetDefault
            {
                OrganizationId = claims.OrganizationId!.Value,
                PaymentMethodId = paymentMethodId
            };

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodSetDefaultProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_SET_DEFAULT, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleSetDefaultPaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleReplacePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodReplaceDto data, CancellationToken cancellationToken)
        {
            var payload = new PaymentMethodReplace
            {
                OrganizationId = claims.OrganizationId!.Value,
                OldPaymentMethodId = paymentMethodId,
                NewPaymentMethodId = data.NewPaymentMethodId!
            };

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodReplaceProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_REPLACE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleReplacePaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleEditPaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodEditDto data, CancellationToken cancellationToken)
        {
            var payload = new PaymentMethodEdit
            {
                OrganizationId = claims.OrganizationId!.Value,
                PaymentMethodId = paymentMethodId,
                ExpMonth = data.ExpMonth!.Value,
                ExpYear = data.ExpYear!.Value
            };

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._paymentMethodEditProducer.PostEventAsync(PaymentTopics.PAYMENT_METHOD_EDIT, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleEditPaymentMethod));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleWebhookReceive(WebhookReceiveDto data, CancellationToken cancellationToken)
        {
            var payload = data.Adapt<WebhookReceive>();

            var e = Event.StartCorrelation(payload, respondToGateway: false);

            await this._webhookReceiveProducer.PostEventAsync(PaymentTopics.PAYMENT_WEBHOOK_RECEIVE, e, cancellationToken: cancellationToken);

            return new OkResult();
        }
    }
}
