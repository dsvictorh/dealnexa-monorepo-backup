using ApiGateway.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Handlers
{
    public interface ISessionHandler
    {
        Task<ActionResult<ApiResponse>> HandleLogIn(ApiResponse response, UserCredentialsDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleStartMfa(ApiResponse response, string token, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleCompleteMfa(ApiResponse response, string token, MfaInfoDto data, CancellationToken cancellationToken);
        Task<ActionResult<ApiResponse>> HandleRefreshSession(ApiResponse response, string token, CancellationToken cancellationToken);
    }
}
