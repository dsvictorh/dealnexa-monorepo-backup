using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("organizations/{organizationId:int}/deals")]
    [AuthorizeOrganization(allOrganization: true)]
    public class DealController : ControllerBase
    {
        private readonly IDealHandler _dealHandler;

        public DealController(
           IDealHandler dealHandler
        )
        {
            this._dealHandler = dealHandler;
        }



        [HttpGet]
        public async Task<ActionResult<ApiResponse>> ListUserDeals([FromQuery] FilterUserDealDto data)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleListUserDeals(response, claims, data);
        }

        [HttpGet("{dealId:long}/users-members")]
        [AuthorizeDeal(DealPermissions.TasksCreateEdit)]
        public async Task<ActionResult<ApiResponse>> ListUserDealUsersAndMembers([FromQuery] FilterAppUserDto data)
        {
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            return await this._dealHandler.HandleListDealUsersAndMembers(response, data);
        }

        [HttpGet]
        [Route("{dealId:long}/users")]
        [AuthorizeDeal(DealPermissions.StakeholdersView)]
        public async Task<ActionResult<ApiResponse>> ListDealUsers([FromQuery] FilterPaginatedDto data, long dealId)
        {
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandlePaginatedListDealUsers(response, claims, data, dealId);
        }

        [HttpPost]
        [Route("{dealId:long}/users")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> InsertDealUser(InsertDealUserDto data, long dealId)
        {
            var response = new ApiResponse();
            response.Success = DealUserValidator.ValidateInsert(data, response.Messages);
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleInsertDealUser(response, claims, data, dealId);
        }

        [HttpDelete]
        [Route("{dealId:int}/users/{dealUserId:long}")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> DeleteDealUser(long dealId, int dealUserId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleDeleteDealUser(response, claims, dealId, dealUserId);
        }

        [HttpGet]
        [Route("{dealId:long}/members")]
        [AuthorizeDeal(DealPermissions.MembersView)]
        public async Task<ActionResult<ApiResponse>> ListPaginatedWorkspaceDealOrganizationMembers([FromQuery] FilterPaginatedDto data)
        {
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);
            if (!response.Success)
            {
                return response;
            }
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;
            return await this._dealHandler.HandleListPaginatedWorkspaceDealOrganizationMembers(response, claims, data);
        }

        [HttpGet]
        [Route("{dealId:long}/workspace")]
        public async Task<ActionResult<ApiResponse>> GetWorkspaceDeal(long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleGetWorkspaceDeal(response, claims, dealId);
        }

        [HttpPost]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> InsertDeal(InsertDealDto data)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleInsertDeal(response, claims, data);
        }

        [HttpPatch]
        [Route("{dealId:long}/info")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> UpdateDealInfo(UpdateDealInfoDto data, long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleUpdateDealInfo(response, claims, data, dealId);
        }

        [HttpPatch]
        [Route("{dealId:long}/financials")]
        [AuthorizeDeal(DealPermissions.FinancialsEdit)]
        public async Task<ActionResult<ApiResponse>> UpdateDealFinancials(UpdateDealFinancialsDto data, long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleUpdateDealFinancials(response, claims, data, dealId);
        }

        [HttpPatch]
        [Route("{dealId:long}/status/paused")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> PauseDeal(long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandlePauseDeal(response, claims, dealId);
        }

        [HttpPatch]
        [Route("{dealId:long}/status/active")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> ResumeDeal(long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleResumeDeal(response, claims, dealId);
        }

        [HttpPatch]
        [Route("{dealId:long}/status/discontinued")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> DiscontinueDeal(long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleDiscontinueDeal(response, claims, dealId);
        }

        [HttpPatch]
        [Route("{dealId:long}/status/archived")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> ArchiveDeal(long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleArchiveDeal(response, claims, dealId);
        }

        [HttpPatch]
        [Route("{dealId:long}/stage/next")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> MoveDealToNextStage(long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleMoveDealToNextStage(response, claims, dealId);
        }

        [HttpPatch]
        [Route("{dealId:long}/stage/previous")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> MoveDealToPreviousStage(long dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleMoveDealToPreviousStage(response, claims, dealId);
        }
    }
}
