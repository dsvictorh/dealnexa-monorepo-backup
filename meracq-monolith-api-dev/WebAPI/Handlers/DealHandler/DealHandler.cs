using BusinessLayer.Commands;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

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
        public async Task<ActionResult<ApiResponse>> HandlePaginatedListDealUsers(ApiResponse response, UserAuthorizationClaims claims, FilterPaginatedDto data, long dealId)
        {
            var command = claims.Adapt<ListPaginatedDealUsers>();
            data.Adapt(command);
            command.DealId = dealId;

            var dealUsers = await this._dealService.ListPaginatedDealUsers(command);
            response.Data = dealUsers.Adapt<GetPaginatedDto<GetDealUserDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertDealUser(ApiResponse response, UserAuthorizationClaims claims, InsertDealUserDto data, long dealId)
        {
            var command = claims.Adapt<InsertDealUser>();
            data.Adapt(command);
            command.DealId = dealId;

            var dealUser = await this._dealService.InsertDealUser(command);
            if (dealUser == null)
            {
                return HttpErrors.NotFound("Deal does not exist");
            }

            response.Data = dealUser.Adapt<GetDealUserDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteDealUser(ApiResponse response, UserAuthorizationClaims claims, long dealId, int dealUserId)
        {
            var command = claims.Adapt<DeleteDealUser>();
            command.DealId = dealId;
            command.DealUserId = dealUserId;

            var dealUser = await this._dealService.DeleteDealUser(command);
            if (dealUser == null)
            {
                return HttpErrors.NotFound("Stakeholder does not exist");
            }

            response.Data = dealUser.Adapt<GetDealUserDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleListDealUsersAndMembers(ApiResponse response, FilterPaginatedDto data)
        {
            var command = data.Adapt<ListAuthorizedPaginatedCommand>();

            var appUsers = await this._dealService.ListPaginatedDealUsersAndMembers(command);
            response.Data = appUsers.Adapt<GetPaginatedDto<GetAppUserDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleListPaginatedWorkspaceDealOrganizationMembers(ApiResponse response, UserAuthorizationClaims claims, FilterPaginatedDto data)
        {
            var command = claims.Adapt<ListAuthorizedPaginatedCommand>();
            data.Adapt(command);

            var members = await this._dealService.ListPaginatedWorkspaceDealOrganizationMembers(command);
            response.Data = members.Adapt<GetPaginatedDto<GetDealOrganizationMemberDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleGetWorkspaceDeal(ApiResponse response, UserAuthorizationClaims claims, long dealId)
        {
            var command = claims.Adapt<GetWorkspaceDeal>();
            command.DealId = dealId;

            var workspaceDeal = await this._dealService.GetWorkspaceDeal(command);
            if (workspaceDeal == null)
            {
                return HttpErrors.NotFound("Deal does not exist");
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
                    : HttpErrors.NotFound("Deal does not exist");

            }

            response.Data = deal.Adapt<GetDealDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateDealFinancials(ApiResponse response, UserAuthorizationClaims claims, UpdateDealFinancialsDto data, long dealId)
        {
            var command = claims.Adapt<UpdateDealFinancials>();
            data.Adapt(command);
            command.DealId = dealId;

            var deal = await this._dealService.UpdateDealFinancials(command, response.Messages);
            if (deal == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound("Deal does not exist");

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
                    : HttpErrors.NotFound("Deal does not exist");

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
                    : HttpErrors.NotFound("Deal does not exist");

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
                    : HttpErrors.NotFound("Deal does not exist");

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
                    : HttpErrors.NotFound("Deal does not exist");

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
                    : HttpErrors.NotFound("Deal does not exist");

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
                    : HttpErrors.NotFound("Deal does not exist");

            }

            response.Data = dealProgress.Adapt<GetDealProgressDto>();

            return response;
        }
    }
}
