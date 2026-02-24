using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IOrganizationTeamHandler
    {
        Task<ActionResult<ApiResponse>> HandleListOrganizationTeams(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationTeamDto data);
        Task<ActionResult<ApiResponse>> HandleGetOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, int organizationTeamId);
        Task<ActionResult<ApiResponse>> HandleInsertOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationTeamDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationTeamDto data, int organizationTeamId);
        Task<ActionResult<ApiResponse>> HandleDeleteOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, int organizationTeamId);
    }
}
