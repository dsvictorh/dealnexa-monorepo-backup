using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [Route("organizations/{organizationId:int}/companies/{organizationCompanyId:int}/teams")]
    [AuthorizeOrganizationCompany]
    [ApiController]
    public class OrganizationCompanyTeamController : ControllerBase
    {
        private readonly IOrganizationCompanyTeamHandler _companyTeamHandler;

        public OrganizationCompanyTeamController(
            IOrganizationCompanyTeamHandler companyTeamHandler
        )
        {
            this._companyTeamHandler = companyTeamHandler;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> ListCompanyTeams()
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyTeamHandler.HandleListOrganizationCompanyTeams(response, claims);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> InsertCompanyTeam(InsertOrganizationCompanyTeamDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationCompanyTeamValidator.ValidateInsert(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyTeamHandler.HandleInsertOrganizationCompanyTeam(response, claims, data);
        }

        [HttpDelete]
        [Route("{organizationCompanyTeamId:int}")]
        public async Task<ActionResult<ApiResponse>> DeleteCompanyTeam(int organizationCompanyTeamId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyTeamHandler.HandleDeleteOrganizationCompanyTeam(response, claims, organizationCompanyTeamId);
        }
    }
}
