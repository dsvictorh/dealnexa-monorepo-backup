using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("deals/{dealId:long}/tasks")]
    public class DealTaskController : ControllerBase
    {
        private readonly IDealTaskHandler _dealTaskHandler;

        public DealTaskController(
            IDealTaskHandler dealTaskHandler
        )
        {
            this._dealTaskHandler = dealTaskHandler;
        }

        [HttpGet]
        [AuthorizeDeal(DealPermissions.TasksViewComment)]
        public async Task<ActionResult<ApiResponse>> ListDealTasks()
        {
            var response = new ApiResponse();

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealTaskHandler.HandleListDealTasks(response, claims);
        }


        [HttpPost]
        [AuthorizeDeal(DealPermissions.TasksCreateEdit)]
        public async Task<ActionResult<ApiResponse>> InsertDealTask(InsertUpdateDealTaskDto data)
        {
            var response = new ApiResponse();
            response.Success = DealTaskValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealTaskHandler.HandleInsertDealTask(response, claims, data);
        }

        [HttpPut]
        [Route("{dealTaskId:int}")]
        [AuthorizeDeal(DealPermissions.TasksCreateEdit)]
        public async Task<ActionResult<ApiResponse>> UpdateDealTask(InsertUpdateDealTaskDto data, int dealTaskId)
        {
            var response = new ApiResponse();
            response.Success = DealTaskValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealTaskHandler.HandleUpdateDealTask(response, claims, data, dealTaskId);
        }

        [HttpDelete]
        [Route("{dealTaskId:int}")]
        [AuthorizeDeal(DealPermissions.TasksDelete)]
        public async Task<ActionResult<ApiResponse>> DeleteDealTask(int dealTaskId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealTaskHandler.HandleDeleteDealTask(response, claims, dealTaskId);
        }
    }
}
