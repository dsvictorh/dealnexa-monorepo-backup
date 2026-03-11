using BusinessLayer.Commands;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public class DealTaskHandler : IDealTaskHandler
    {
        private readonly IDealTaskService _dealTaskService;

        public DealTaskHandler(
           IDealTaskService dealTaskService
        )
        {
            this._dealTaskService = dealTaskService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListDealTasks(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<AuthorizeCommand>();

            var dealTasks = await this._dealTaskService.ListDealTasks(command);
            response.Data = dealTasks.Adapt<List<GetDealTaskDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertDealTask(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealTaskDto data)
        {
            var command = claims.Adapt<InsertDealTask>();
            data.Adapt(command);

            var dealTask = await this._dealTaskService.InsertDealTask(command, response.Messages);
            if (dealTask == null)
            {
                return HttpErrors.Forbidden(response.Messages);

            }

            response.Data = dealTask.Adapt<GetDealTaskDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateDealTask(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealTaskDto data, long dealTaskId)
        {
            var command = claims.Adapt<UpdateDealTask>();
            data.Adapt(command);
            command.DealTaskId = dealTaskId;

            var dealTask = await this._dealTaskService.UpdateDealTask(command, response.Messages);
            if (dealTask == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound("Task does not exist");

            }

            response.Data = dealTask.Adapt<GetDealTaskDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteDealTask(ApiResponse response, UserAuthorizationClaims claims, long dealTaskId)
        {
            var command = claims.Adapt<DeleteDealTask>();
            command.DealTaskId = dealTaskId;

            var dealTask = await this._dealTaskService.DeleteDealTask(command, response.Messages);
            if (dealTask == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound("Task does not exist");
            }

            response.Data = dealTask.Adapt<GetDealTaskDto>();
            return response;
        }
    }
}
