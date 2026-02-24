using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("organizations/{organizationId:int}/deals")]
    [AuthorizeOrganization(OrganizationRoles.Admin)]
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

        [HttpGet]
        [Route("{dealId:int}/workspace")]
        public async Task<ActionResult<ApiResponse>> GetWorkspaceDeal(int dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleGetWorkspaceDeal(response, claims, dealId);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> InsertDeal(InsertUpdateDealInfoDto data)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleInsertDeal(response, claims, data);
        }

        [HttpPatch]
        [Route("{dealId:int}/info")]
        [AuthorizeDeal]
        public async Task<ActionResult<ApiResponse>> UpdateDealInfo(InsertUpdateDealInfoDto data, int dealId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealHandler.HandleUpdateDealInfo(response, claims, data, dealId);
        }
    }
}
