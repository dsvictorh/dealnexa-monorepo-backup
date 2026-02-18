using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [Route("organizations/{organizationId:int}/organization-teams")]
    [ApiController]
    public class OrganizationTeamController : ControllerBase
    {
        private readonly IOrganizationTeamHandler _organizationTeamHandler;

        public OrganizationTeamController(
            IOrganizationTeamHandler organizationTeamHandler
        )
        {
            this._organizationTeamHandler = organizationTeamHandler;
        }

        [HttpGet]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> ListOrganizationTeams([FromQuery] FilterOrganizationTeamDto data)
        {
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleListOrganizationTeams(response, claims, data);
        }

        [HttpPost]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> InsertOrganizationTeam(InsertUpdateOrganizationTeamDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationTeamValidator.ValidateInsertUpdateOrganizationTeam(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleInsertOrganizationTeam(response, claims, data);
        }

        [HttpPut]
        [Route("{organizationTeamId:int}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> UpdateOrganizationTeam(InsertUpdateOrganizationTeamDto data, int organizationTeamId)
        {
            var response = new ApiResponse();
            response.Success = OrganizationTeamValidator.ValidateInsertUpdateOrganizationTeam(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleUpdateOrganizationTeam(response, claims, data, organizationTeamId);
        }

        [HttpDelete]
        [Route("{organizationTeamId:int}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> DeleteOrganizationTeam(int organizationTeamId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleDeleteOrganizationTeam(response, claims, organizationTeamId);
        }
    }
}
