using ApiGateway.DataTransferObjects;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public interface IPaymentHandler
    {
        Task<ActionResult<ApiResponse>> HandleCreatePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, PaymentMethodCreateDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleListPaymentMethods(UserAuthorizationClaims claims, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleDeletePaymentMethod(UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleSetDefaultPaymentMethod(UserAuthorizationClaims claims, string paymentMethodId, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleReplacePaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodReplaceDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleEditPaymentMethod(ApiResponse response, UserAuthorizationClaims claims, string paymentMethodId, PaymentMethodEditDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleWebhookReceive(WebhookReceiveDto data, CancellationToken cancellationToken);
    }
}
