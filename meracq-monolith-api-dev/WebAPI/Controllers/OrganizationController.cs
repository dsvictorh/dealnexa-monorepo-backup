using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("organizations")]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationHandler _organizationHandler;

        public OrganizationController(
           IOrganizationHandler organizationHandler
        )
        {
            this._organizationHandler = organizationHandler;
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
        public async Task<ActionResult<ApiResponse>> InsertOrganization(InsertUpdateOrganizationDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationValidator.ValidateInsertUpdateOrganization(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationHandler.HandleInsertOrganization(response, claims, data);
        }

        [HttpPut]
        [Route("{organizationId:int}")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> UpdateOrganization(InsertUpdateOrganizationDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationValidator.ValidateInsertUpdateOrganization(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._organizationHandler.HandleUpdateOrganizationInfo(response, claims, data);
        }
    }
}
