using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IDealHandler
    {
        Task<ActionResult<ApiResponse>> HandleListUserDeals(ApiResponse response, UserAuthorizationClaims claims, FilterUserDealDto data);
        Task<ActionResult<ApiResponse>> HandleGetWorkspaceDeal(ApiResponse response, UserAuthorizationClaims claims, int dealId);
        Task<ActionResult<ApiResponse>> HandleInsertDeal(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealInfoDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateDealInfo(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealInfoDto data, int dealId);
    }
}
