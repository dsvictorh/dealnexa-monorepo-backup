using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.Constants;
using WebApi.DataTransferObjects;
using WebApi.Handlers;
using WebApi.Validators;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("organizations/{organizationId:int}/companies/{organizationCompanyId:int}/members")]
    [AuthorizeOrganizationCompany]
    public class OrganizationCompanyMemberController : ControllerBase
    {
        private readonly IOrganizationCompanyMemberHandler _companyMemberHandler;

        public OrganizationCompanyMemberController(
           IOrganizationCompanyMemberHandler companyMemberHandler
        )
        {
            this._companyMemberHandler = companyMemberHandler;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> ListUserCompanyMembers([FromQuery] FilterOrganizationCompanyMemberDto data)
        { 
            var response = new ApiResponse();
            response.Success = PaginationValidator.ValidateListPaginated(data, response.Messages);

            if (!response.Success) 
            {
                return response;
            }


            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;
            
            return await this._companyMemberHandler.HandleListOrganizationCompanyMembers(response, claims, data);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> InsertCompanyMember(InsertOrganizationCompanyMemberDto data)
        {
            var response = new ApiResponse();
            response.Success = OrganizationCompanyMemberValidator.ValidateInsert(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyMemberHandler.HandleInsertOrganizationCompanyMember(response, claims, data);
        }

        [HttpPut]
        [Route("{companyMemberId:int}")]
        public async Task<ActionResult<ApiResponse>> UpdateCompanyMember(UpdateOrganizationCompanyMemberDto data, int companyMemberId)
        {
            var response = new ApiResponse();
            response.Success = OrganizationCompanyMemberValidator.ValidateUpdate(data, response.Messages);
            
            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyMemberHandler.HandleUpdateOrganizationCompanyMember(response, claims, data, companyMemberId);
        }

        [HttpDelete]
        [Route("{companyMemberId:int}")]
        public async Task<ActionResult<ApiResponse>> DeleteCompanyMember(int companyMemberId)
        {
            var response = new ApiResponse();

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._companyMemberHandler.HandleDeleteOrganizationCompanyMember(response, claims, companyMemberId);
        }
    }
}
