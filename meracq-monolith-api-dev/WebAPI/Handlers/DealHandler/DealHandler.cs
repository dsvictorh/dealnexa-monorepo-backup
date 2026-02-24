using BusinessLayer.Commands;
using BusinessLayer.Results;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;
using WebApi.Extensions;
using WebApi.Utils;

namespace WebApi.Handlers
{
    public class DealHandler : IDealHandler
    {
        private readonly IDealService _dealService;

        public DealHandler(
           IDealService dealService
        )
        {
            this._dealService = dealService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListUserDeals(ApiResponse response, UserAuthorizationClaims claims, FilterUserDealDto data)
        {
            var command = claims.Adapt<ListUserDeals>();
            data.Adapt(command);

            var deals = await this._dealService.ListUserDeals(command);
            response.Data = deals.Adapt<List<GetUserDealDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleGetWorkspaceDeal(ApiResponse response, UserAuthorizationClaims claims, int dealId)
        {
            var command = claims.Adapt<GetWorkspaceDeal>();
            command.DealId = dealId;

            var workspaceDeal = await this._dealService.GetWorkspaceDeal(command);
            if (workspaceDeal == null)
            {
                return HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel(false)}");
            }

            response.Data = workspaceDeal.Adapt<GetWorkspaceDealDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertDeal(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealInfoDto data)
        {
            var command = claims.Adapt<InsertDeal>();
            data.Adapt(command);

            var deal = await this._dealService.InsertDeal(command, response.Messages);
            if (deal == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : throw new Exception($"{nameof(DealResult).ResultLabel()} unexpectedly failed to insert.");

            }

            response.Data = deal.Adapt<GetUserDealDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateDealInfo(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateDealInfoDto data, int dealId)
        {
            var command = claims.Adapt<UpdateDealInfo>();
            data.Adapt(command);
            command.DealId = dealId;

            var deal = await this._dealService.UpdateDealInfo(command, response.Messages);
            if (deal == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel()}");

            }

            response.Data = deal.Adapt<GetUserDealDto>();

            return response;
        }
    }
}
