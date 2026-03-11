using ApiGateway.DataTransferObjects;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public interface IOrganizationCustomerHandler
    {
        Task<ActionResult<ApiResponse>> HandleCreateCustomer(ApiResponse response, UserAuthorizationClaims claims, CustomerDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleGetCustomer(ApiResponse response, UserAuthorizationClaims claims, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleUpdateCustomer(ApiResponse response, UserAuthorizationClaims claims, CustomerDto data, CancellationToken cancellationToken);
    }
}
