using BusinessLayer.Commands;
using BusinessLayer.Results;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;
using WebApi.Extensions;

namespace WebApi.Handlers
{
    public class DealMilestoneHandler : IDealMilestoneHandler
    {
        private readonly IDealMilestoneService _dealMilestoneService;

        public DealMilestoneHandler(
           IDealMilestoneService dealMilestoneService
        )
        {
            this._dealMilestoneService = dealMilestoneService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListDealMilestones(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<AuthorizeCommand>();

            var dealMilestones = await this._dealMilestoneService.ListDealMilestones(command);
            response.Data = dealMilestones.Adapt<List<GetDealMilestoneDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertDealMilestone(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealMilestoneDto data)
        {
            var command = claims.Adapt<InsertDealMilestone>();
            data.Adapt(command);

            var dealMilestone = await this._dealMilestoneService.InsertDealMilestone(command, response.Messages);
            if (dealMilestone == null)
            {
                return HttpErrors.Forbidden(response.Messages);

            }

            response.Data = dealMilestone.Adapt<GetDealMilestoneDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateDealMilestone(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealMilestoneDto data, long dealMilestoneId)
        {
            var command = claims.Adapt<UpdateDealMilestone>();
            data.Adapt(command);
            command.DealMilestoneId = dealMilestoneId;

            var dealMilestone = await this._dealMilestoneService.UpdateDealMilestone(command, response.Messages);
            if (dealMilestone == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealMilestoneResult).ResultLabel()} doesn't exist in this {nameof(DealResult).ResultLabel()}");

            }

            response.Data = dealMilestone.Adapt<GetDealMilestoneDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteDealMilestone(ApiResponse response, UserAuthorizationClaims claims, long dealMilestoneId)
        {
            var command = claims.Adapt<DeleteDealMilestone>();
            command.DealMilestoneId = dealMilestoneId;

            var dealMilestone = await this._dealMilestoneService.DeleteDealMilestone(command, response.Messages);
            if (dealMilestone == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealMilestoneResult).ResultLabel()} doesn't exist in this {nameof(DealResult).ResultLabel()}");
            }

            response.Data = dealMilestone.Adapt<GetDealMilestoneDto>();
            return response;
        }
    }
}
