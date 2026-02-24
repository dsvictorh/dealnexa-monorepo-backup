using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("organizations/{organizationId:int}/teams")]
    [AuthorizeOrganization(OrganizationRoles.Admin)]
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

        [HttpGet]
        [Route("{organizationTeamId:int}")]
        public async Task<ActionResult<ApiResponse>> GetOrganizationTeam(int organizationTeamId)
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleGetOrganizationTeam(response, claims, organizationTeamId);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> InsertOrganizationTeam(InsertUpdateOrganizationTeamDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationTeamValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleInsertOrganizationTeam(response, claims, data);
        }

        [HttpPut]
        [Route("{organizationTeamId:int}")]
        public async Task<ActionResult<ApiResponse>> UpdateOrganizationTeam(InsertUpdateOrganizationTeamDto data, int organizationTeamId)
        {
            var response = new ApiResponse();
            response.Success = OrganizationTeamValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleUpdateOrganizationTeam(response, claims, data, organizationTeamId);
        }

        [HttpDelete]
        [Route("{organizationTeamId:int}")]
        public async Task<ActionResult<ApiResponse>> DeleteOrganizationTeam(int organizationTeamId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamHandler.HandleDeleteOrganizationTeam(response, claims, organizationTeamId);
        }
    }
}
