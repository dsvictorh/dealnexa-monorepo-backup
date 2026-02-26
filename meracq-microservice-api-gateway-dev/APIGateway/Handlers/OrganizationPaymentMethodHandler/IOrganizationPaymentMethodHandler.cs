using ApiGateway.DataTransferObjects;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public interface IOrganizationPaymentMethodHandler
    {
        Task<ActionResult<ApiResponse>> HandleListPaymentMethods(ApiResponse response, UserAuthorizationClaims claims, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleCreatePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, PaymentMethodRegistrationDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleSetDefaultPaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleReplacePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodReplacementDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleEditPaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodExpirationDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleDeletePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken);
    }
}
