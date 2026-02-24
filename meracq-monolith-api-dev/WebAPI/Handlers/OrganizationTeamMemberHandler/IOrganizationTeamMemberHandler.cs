using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IOrganizationTeamMemberHandler
    {
        Task<ActionResult<ApiResponse>> HandleListOrganizationTeamMembers(ApiResponse response, UserAuthorizationClaims claims, FilterPaginatedDto data, int organizationTeamId);
        Task<ActionResult<ApiResponse>> HandleInsertOrganizationTeamMember(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationTeamMemberDto data, int organizationTeamId);
        Task<ActionResult<ApiResponse>> HandleUpdateOrganizationTeamMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationTeamMemberDto data, int organizationTeamId, int organizationTeamMemberId);
        Task<ActionResult<ApiResponse>> HandleDeleteOrganizationTeamMember(ApiResponse response, UserAuthorizationClaims claims, int organizationTeamId, int organizationTeamMemberId);
    }
}