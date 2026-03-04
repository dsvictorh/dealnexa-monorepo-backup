using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IDealMilestoneHandler
    {
        Task<ActionResult<ApiResponse>> HandleListDealMilestones(ApiResponse response, UserAuthorizationClaims claims);
        Task<ActionResult<ApiResponse>> HandleInsertDealMilestone(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealMilestoneDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateDealMilestone(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealMilestoneDto data, long dealMilestoneId);
        Task<ActionResult<ApiResponse>> HandleDeleteDealMilestone(ApiResponse response, UserAuthorizationClaims claims, long dealMilestoneId);
    }
}
