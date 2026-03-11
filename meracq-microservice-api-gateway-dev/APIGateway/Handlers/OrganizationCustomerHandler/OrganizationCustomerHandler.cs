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
    public class OrganizationCustomerHandler : IOrganizationCustomerHandler
    {
        private readonly IClientProducer<Event<CustomerInfo>> _customerInfoProducer;
        private readonly IClientProducer<Event<CustomerIdentifier>> _customerIdentifierProducer;
        private readonly IResponseManager _responseManager;

        public OrganizationCustomerHandler(
            IClientProducer<Event<CustomerInfo>> customerInfoProducer,
            IClientProducer<Event<CustomerIdentifier>> customerIdentifierProducer,
            IResponseManager responseManager
        )
        {
            this._customerInfoProducer = customerInfoProducer;
            this._customerIdentifierProducer = customerIdentifierProducer;
            this._responseManager = responseManager;
        }

        public async Task<ActionResult<ApiResponse>> HandleCreateCustomer(ApiResponse response, UserAuthorizationClaims claims, CustomerDto data, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<CustomerInfo>();
            data.Adapt(payload);

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._customerInfoProducer.PostEventAsync(CustomerTopics.CUSTOMER_CREATE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleCreateCustomer));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleGetCustomer(ApiResponse response, UserAuthorizationClaims claims, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<CustomerIdentifier>();

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._customerIdentifierProducer.PostEventAsync(CustomerTopics.CUSTOMER_GET, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleGetCustomer));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateCustomer(ApiResponse response, UserAuthorizationClaims claims, CustomerDto data, CancellationToken cancellationToken)
        {
            var payload = claims.Adapt<CustomerInfo>();
            data.Adapt(payload);

            var e = Event.StartCorrelation(payload, respondToGateway: true);
            this._responseManager.WaitForResponse(
                e.CorrelationId,
                TimeSpan.FromSeconds(10),
                cancellationToken
            );

            await this._customerInfoProducer.PostEventAsync(CustomerTopics.CUSTOMER_UPDATE, e, cancellationToken: cancellationToken);

            var gatewayResponse = await this._responseManager.GetResponse(e.CorrelationId, nameof(this.HandleUpdateCustomer));
            gatewayResponse.Adapt(response);

            return HttpResponses.Response(response);
        }
    }
}
