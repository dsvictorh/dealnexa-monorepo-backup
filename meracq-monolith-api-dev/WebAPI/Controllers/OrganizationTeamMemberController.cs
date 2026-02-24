using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("organizations/{organizationId:int}/teams/{organizationTeamId:int}/members")]
    [AuthorizeOrganization(OrganizationRoles.Admin)]
    public class OrganizationTeamMemberController : ControllerBase
    {
        private readonly IOrganizationTeamMemberHandler _organizationTeamMemberHandler;

        public OrganizationTeamMemberController(IOrganizationTeamMemberHandler organizationTeamMemberHandler)
        {
            this._organizationTeamMemberHandler = organizationTeamMemberHandler;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> ListOrganizationTeamMembers([FromQuery] FilterPaginatedDto data, int organizationTeamId)
        {
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamMemberHandler.HandleListOrganizationTeamMembers(response, claims, data, organizationTeamId);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> InsertOrganizationTeamMember(InsertOrganizationTeamMemberDto data, int organizationTeamId)
        {
            var response = new ApiResponse();
            response.Success = OrganizationTeamMemberValidator.ValidateInsertOrganizationTeamMember(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamMemberHandler.HandleInsertOrganizationTeamMember(response, claims, data, organizationTeamId);
        }

        [HttpPut]
        [Route("{organizationTeamMemberId:int}")]
        public async Task<ActionResult<ApiResponse>> UpdateOrganizationTeamMember(UpdateOrganizationTeamMemberDto data, int organizationTeamId, int organizationTeamMemberId)
        {
            var response = new ApiResponse();
            response.Success = OrganizationTeamMemberValidator.ValidateUpdateOrganizationTeamMember(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamMemberHandler.HandleUpdateOrganizationTeamMember(response, claims, data, organizationTeamId, organizationTeamMemberId);
        }

        [HttpDelete]
        [Route("{organizationTeamMemberId:int}")]
        public async Task<ActionResult<ApiResponse>> DeleteOrganizationTeamMember(int organizationTeamId, int organizationTeamMemberId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationTeamMemberHandler.HandleDeleteOrganizationTeamMember(response, claims, organizationTeamId, organizationTeamMemberId);
        }
    }
}