using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IOrganizationCompanyTeamHandler
    {
        Task<ActionResult<ApiResponse>> HandleListOrganizationCompanyTeams(ApiResponse response, UserAuthorizationClaims claims);
        Task<ActionResult<ApiResponse>> HandleInsertOrganizationCompanyTeam(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationCompanyTeamDto data);
        Task<ActionResult<ApiResponse>> HandleDeleteOrganizationCompanyTeam(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyTeamId);
    }
}
