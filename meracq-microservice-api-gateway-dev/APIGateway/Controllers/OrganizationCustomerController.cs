using ApiGateway.Constants;
using ApiGateway.DataTransferObjects;
using ApiGateway.Handlers;
using ApiGateway.Validators;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    [Route("organizations/{organizationId:int}/customer")]
    [AuthorizeOrganization(OrganizationRoles.Admin)]
    [ApiController]
    public class OrganizationCustomerController : ControllerBase
    {
        private readonly IOrganizationCustomerHandler _handler;

        public OrganizationCustomerController(
            IOrganizationCustomerHandler handler
        )
        {
            this._handler = handler;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> CreateCustomer(int organizationId, CustomerDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = CustomerValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleCreateCustomer(response, claims, data, cancellationToken);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> GetCustomer(int organizationId, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleGetCustomer(response, claims, cancellationToken);
        }

        [HttpPatch]
        public async Task<ActionResult<ApiResponse>> UpdateCustomer(int organizationId, CustomerDto data, CancellationToken cancellationToken)
        {
            var response = new ApiResponse();
            response.Success = CustomerValidator.Validate(data, response.Messages);

            if (!response.Success)
            {
                return response;
            }

            var claims = (UserAuthorizationClaims)HttpContext.Items[Authorization.CLAIMS_CONTEXT_KEY]!;

            return await this._handler.HandleUpdateCustomer(response, claims, data, cancellationToken);
        }
    }
}
