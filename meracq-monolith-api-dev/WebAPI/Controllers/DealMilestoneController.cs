using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("deals/{dealId:int}/milestones")]
    [AuthorizeDeal]
    public class DealMilestoneController : ControllerBase
    {
        private readonly IDealMilestoneHandler _dealMilestoneHandler;

        public DealMilestoneController(
            IDealMilestoneHandler dealMilestoneHandler
        )
        {
            this._dealMilestoneHandler = dealMilestoneHandler;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> ListDealMilestones()
        {
            var response = new ApiResponse();

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealMilestoneHandler.HandleListDealMilestones(response, claims);
        }


        [HttpPost]
        public async Task<ActionResult<ApiResponse>> InsertDealMilestone(InsertUpdateDealMilestoneDto data)
        {
            var response = new ApiResponse();
            response.Success = DealMilestoneValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealMilestoneHandler.HandleInsertDealMilestone(response, claims, data);
        }

        [HttpPut]
        [Route("{dealMilestoneId:int}")]
        public async Task<ActionResult<ApiResponse>> UpdateDealMilestone(InsertUpdateDealMilestoneDto data, int dealMilestoneId)
        {
            var response = new ApiResponse();
            response.Success = DealMilestoneValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealMilestoneHandler.HandleUpdateDealMilestone(response, claims, data, dealMilestoneId);
        }

        [HttpDelete]
        [Route("{dealMilestoneId:int}")]
        public async Task<ActionResult<ApiResponse>> DeleteDealMilestone(int dealMilestoneId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._dealMilestoneHandler.HandleDeleteDealMilestone(response, claims, dealMilestoneId);
        }
    }
}
