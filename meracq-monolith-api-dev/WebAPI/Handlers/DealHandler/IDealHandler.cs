using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IDealHandler
    {
        Task<ActionResult<ApiResponse>> HandleListUserDeals(ApiResponse response, UserAuthorizationClaims claims, FilterUserDealDto data);
        Task<ActionResult<ApiResponse>> HandleGetWorkspaceDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId);
        Task<ActionResult<ApiResponse>> HandleInsertDeal(ApiResponse response, UserAuthorizationClaims claims, InsertDealDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateDealInfo(ApiResponse response, UserAuthorizationClaims claims, UpdateDealInfoDto data, long dealId);
        Task<ActionResult<ApiResponse>> HandlePauseDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId);
        Task<ActionResult<ApiResponse>> HandleResumeDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId);
        Task<ActionResult<ApiResponse>> HandleDiscontinueDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId);
        Task<ActionResult<ApiResponse>> HandleArchiveDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId);
        Task<ActionResult<ApiResponse>> HandleMoveDealToNextStage(ApiResponse response, UserAuthorizationClaims claims, long dealId);
        Task<ActionResult<ApiResponse>> HandleMoveDealToPreviousStage(ApiResponse response, UserAuthorizationClaims claims, long dealId);
    }
}
