using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface ICompanyHandler
    {
        Task<ActionResult<ApiResponse>> HandleListCompanies(ApiResponse response, UserAuthorizationClaims claims, FilterCompanyDto data);
        Task<ActionResult<ApiResponse>> HandleInsertCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateCompanyDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateCompanyDto data);
        Task<ActionResult<ApiResponse>> HandleDeleteCompany(ApiResponse response, UserAuthorizationClaims claims);
    }
}
