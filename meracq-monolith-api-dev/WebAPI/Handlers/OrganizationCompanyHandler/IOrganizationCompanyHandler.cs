using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IOrganizationCompanyHandler
    {
        Task<ActionResult<ApiResponse>> HandleListOrganizationCompanies(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationCompanyDto data);
        Task<ActionResult<ApiResponse>> HandleGetOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyId);
        Task<ActionResult<ApiResponse>> HandleInsertOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationCompanyDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationCompanyDto data, int organizationCompanyId);
        Task<ActionResult<ApiResponse>> HandleDeleteOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyId);
    }
}
