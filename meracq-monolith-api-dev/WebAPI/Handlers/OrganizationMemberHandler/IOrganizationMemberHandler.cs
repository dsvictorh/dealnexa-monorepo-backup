using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IOrganizationMemberHandler
    {
        Task<ActionResult<ApiResponse>> HandleListOrganizationMembers(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationMemberDto data);
        Task<ActionResult<ApiResponse>> HandleInsertOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationMemberDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationMemberDto data, int organizationMemberId);
        Task<ActionResult<ApiResponse>> HandleDeleteOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, int organizationMemberId);
    }
}
