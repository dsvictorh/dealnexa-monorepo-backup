using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public interface IDealTaskHandler
    {
        Task<ActionResult<ApiResponse>> HandleListDealTasks(ApiResponse response, UserAuthorizationClaims claims);
        Task<ActionResult<ApiResponse>> HandleInsertDealTask(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealTaskDto data);
        Task<ActionResult<ApiResponse>> HandleUpdateDealTask(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealTaskDto data, long dealTaskId);
        Task<ActionResult<ApiResponse>> HandleDeleteDealTask(ApiResponse response, UserAuthorizationClaims claims, long dealTaskId);
    }
}
