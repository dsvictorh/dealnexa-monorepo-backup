using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IOrganizationCompanyMemberHandler
    {
        Task<ActionResult<ApiResponse>> HandleListOrganizationCompanyMembers(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationCompanyMemberDto data);
        Task<ActionResult<ApiResponse>> HandleInsertOrganizationCompanyMember(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationCompanyMemberDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateOrganizationCompanyMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationCompanyMemberDto data, int organizationCompanyMemberId);
        Task<ActionResult<ApiResponse>> HandleDeleteOrganizationCompanyMember(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyMemberId);
    }
}
