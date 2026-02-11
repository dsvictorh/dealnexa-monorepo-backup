using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [Route("organizations")]
    [ApiController]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationHandler _organizationHandler;

        public OrganizationController(
           IOrganizationHandler userHandler
        )
        {
            this._organizationHandler = userHandler;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> ListUserOrganizations()
        { 
            var response = new ApiResponse();
            
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;
            
            return await this._organizationHandler.HandleListUserOrganizations(response, claims);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ApiResponse>> InsertOrganization(InsertUpdateOrganizationDTO data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationValidator.ValidateOrganizationInfo(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationHandler.HandleInsertOrganization(response, claims, data);
        }

        [HttpPut]
        [Route("{organizationId:long}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> UpdateOrganization(long organizationId, InsertUpdateOrganizationDTO data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationValidator.ValidateOrganizationInfo(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            return await this._organizationHandler.HandleUpdateOrganizationInfo(response, organizationId, data);
        }
    }
}
