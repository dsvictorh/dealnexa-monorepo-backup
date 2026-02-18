using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyHandler _companyHandler;

        public CompanyController(
           ICompanyHandler companyHandler
        )
        {
            this._companyHandler = companyHandler;
        }

        [HttpGet]
        [Route("organizations/{organizationId:int}/companies")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> ListOrganizationCompanies([FromQuery] FilterCompanyDto data)
        { 
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success) 
            {
                return response;
            }


            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;
            
            return await this._companyHandler.HandleListCompanies(response, claims, data);
        }

        [HttpPost]
        [Route("organizations/{organizationId:int}/companies")]
        [AuthorizeOrganization(OrganizationRoles.Admin)]
        public async Task<ActionResult<ApiResponse>> InsertCompany(InsertUpdateCompanyDto data)
        {
            var response = new ApiResponse();
            response.Success = CompanyValidator.ValidateInsertUpdateCompany(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleInsertCompany(response, claims, data);
        }

        [HttpPut]
        [Route("companies/{companyId:int}")]
        [AuthorizeCompany]
        public async Task<ActionResult<ApiResponse>> UpdateCompany(InsertUpdateCompanyDto data)
        {
            var response = new ApiResponse();
            response.Success = CompanyValidator.ValidateInsertUpdateCompany(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleUpdateCompany(response, claims, data);
        }

        [HttpDelete]
        [Route("companies/{companyId:int}")]
        [AuthorizeCompany]
        public async Task<ActionResult<ApiResponse>> DeleteCompany()
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyHandler.HandleDeleteCompany(response, claims);
        }
    }
}
