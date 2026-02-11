using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IOrganizationHandler
    {
        Task<ActionResult<ApiResponse>> HandleListUserOrganizations(ApiResponse response, UserAuthorizationClaims claims);
        Task<ActionResult<ApiResponse>> HandleInsertOrganization(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationDTO data);
        Task<ActionResult<ApiResponse>> HandleUpdateOrganizationInfo(ApiResponse response, long organizationId, InsertUpdateOrganizationDTO data);
    }
}
