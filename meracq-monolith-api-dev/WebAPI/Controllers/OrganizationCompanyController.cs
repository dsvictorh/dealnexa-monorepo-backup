using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("organizations/{organizationId:int}/companies")]
    [AuthorizeOrganization(OrganizationRoles.Admin)]
    public class OrganizationCompanyController : ControllerBase
    {
        private readonly IOrganizationCompanyHandler _companyHandler;

        public OrganizationCompanyController(
           IOrganizationCompanyHandler companyHandler
        )
        {
            this._companyHandler = companyHandler;
        }

        [HttpGet]

        public async Task<ActionResult<ApiResponse>> ListOrganizationCompanies([FromQuery] FilterOrganizationCompanyDto data)
        {
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }


            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleListOrganizationCompanies(response, claims, data);
        }

        [HttpGet]
        [Route("{organizationCompanyId:int}")]
        public async Task<ActionResult<ApiResponse>> GetrOrganizationCompany(int organizationCompanyId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleGetOrganizationCompany(response, claims, organizationCompanyId);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> InsertOrganizationCompany(InsertUpdateOrganizationCompanyDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationCompanyValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleInsertOrganizationCompany(response, claims, data);
        }

        [HttpPut]
        [Route("{organizationCompanyId:int}")]
        public async Task<ActionResult<ApiResponse>> UpdateOrganizationCompany(InsertUpdateOrganizationCompanyDto data, int organizationCompanyId)
        {
            var response = new ApiResponse();
            response.Success = OrganizationCompanyValidator.ValidateInsertUpdate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleUpdateOrganizationCompany(response, claims, data, organizationCompanyId);
        }

        [HttpDelete]
        [Route("{organizationCompanyId:int}")]
        [AuthorizeOrganizationCompany]
        public async Task<ActionResult<ApiResponse>> DeleteOrganizationCompany(int organizationCompanyId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleDeleteOrganizationCompany(response, claims, organizationCompanyId);
        }
    }
}
