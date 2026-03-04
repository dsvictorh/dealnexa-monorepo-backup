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

        public async Task<ActionResult<ApiResponse>> HandleGetWorkspaceDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId)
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

        public async Task<ActionResult<ApiResponse>> HandleInsertDeal(ApiResponse response, UserAuthorizationClaims claims, InsertDealDto data)
        {
            var command = claims.Adapt<InsertDeal>();
            data.Adapt(command);

            var deal = await this._dealService.InsertDeal(command, response.Messages);
            if (deal == null)
            {
                return HttpErrors.Forbidden(response.Messages);

            }

            response.Data = deal.Adapt<GetDealDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateDealInfo(ApiResponse response, UserAuthorizationClaims claims, UpdateDealInfoDto data, long dealId)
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

            response.Data = deal.Adapt<GetDealDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandlePauseDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId)
        {
            var command = claims.Adapt<TransitionDeal>();
            command.DealId = dealId;

            var deal = await this._dealService.PauseDeal(command, response.Messages);
            if (deal == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel()}");

            }

            response.Data = deal.Adapt<GetDealStatusDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleResumeDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId)
        {
            var command = claims.Adapt<TransitionDeal>();
            command.DealId = dealId;

            var dealStatus = await this._dealService.ResumeDeal(command, response.Messages);
            if (dealStatus == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel()}");

            }

            response.Data = dealStatus.Adapt<GetDealStatusDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDiscontinueDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId)
        {
            var command = claims.Adapt<TransitionDeal>();
            command.DealId = dealId;

            var dealStatus = await this._dealService.DiscontinueDeal(command, response.Messages);
            if (dealStatus == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel()}");

            }

            response.Data = dealStatus.Adapt<GetDealStatusDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleArchiveDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId)
        {
            var command = claims.Adapt<TransitionDeal>();
            command.DealId = dealId;

            var dealStatus = await this._dealService.ArchiveDeal(command, response.Messages);
            if (dealStatus == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel()}");

            }

            response.Data = dealStatus.Adapt<GetDealStatusDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleMoveDealToNextStage(ApiResponse response, UserAuthorizationClaims claims, long dealId)
        {
           var command = claims.Adapt<TransitionDeal>();
            command.DealId = dealId;

            var dealProgress = await this._dealService.MoveDealToNextStage(command, response.Messages);
            if (dealProgress == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel()}");

            }

            response.Data = dealProgress.Adapt<GetDealProgressDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleMoveDealToPreviousStage(ApiResponse response, UserAuthorizationClaims claims, long dealId)
        {
            var command = claims.Adapt<TransitionDeal>();
            command.DealId = dealId;

            var dealProgress = await this._dealService.MoveDealToPreviousStage(command, response.Messages);
            if (dealProgress == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"{nameof(DealResult).ResultLabel()} doesn't exist in this {nameof(OrganizationResult).ResultLabel()}");

            }

            response.Data = dealProgress.Adapt<GetDealProgressDto>();

            return response;
        }
    }
}
