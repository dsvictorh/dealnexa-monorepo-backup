using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [Route("organizations/{organizationId:int}/organization-members")]
    [ApiController]
    public class OrganizationMemberController : ControllerBase
    {
        private readonly IOrganizationMemberHandler _organizationMemberHandler;

        public OrganizationMemberController(
           IOrganizationMemberHandler organizationMemberHandler
        )
        {
            this._organizationMemberHandler = organizationMemberHandler;
        }

        [HttpGet]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> ListUserOrganizationMembers([FromQuery] FilterOrganizationMemberDto data)
        { 
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success) 
            {
                return response;
            }


            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;
            
            return await this._organizationMemberHandler.HandleListOrganizationMembers(response, claims, data);
        }

        [HttpPost]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> InsertOrganizationMember(InsertOrganizationMemberDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationMemberValidator.ValidateInsertOrganizationMember(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationMemberHandler.HandleInsertOrganizationMember(response, claims, data);
        }

        [HttpPut]
        [Route("{organizationMemberId:int}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> UpdateOrganizationMember(int organizationMemberId, UpdateOrganizationMemberDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationMemberValidator.ValidateUpdateOrganizationMember(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationMemberHandler.HandleUpdateOrganizationMember(response, claims, data, organizationMemberId);
        }

        [HttpDelete]
        [Route("{organizationMemberId:int}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> DeleteOrganizationMember(int organizationMemberId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationMemberHandler.HandleDeleteOrganizationMember(response, claims, organizationMemberId);
        }
    }
}
