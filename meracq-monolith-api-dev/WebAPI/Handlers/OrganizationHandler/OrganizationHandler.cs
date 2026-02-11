using BusinessLayer.Commands;
using BusinessLayer.Results;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;
using WebApi.Extensions;

namespace WebApi.Handlers
{
    public class OrganizationHandler : IOrganizationHandler
    {
        private readonly IOrganizationService _organizationService;

        public OrganizationHandler(
           IOrganizationService organizationService
        )
        {
            this._organizationService = organizationService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListUserOrganizations(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<ListUserOrganizations>();

            var serviceResponse = await this._organizationService.ListUserOrganizations(command);
            serviceResponse.AdaptResponse<ListResult<OrganizationResult>, List<GetOrganizationDTO>>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganization(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationDTO data)
        {
            var command = data.Adapt<InsertOrganization>();
            claims.Adapt(command);

            var serviceResponse = await this._organizationService.InsertOrganization(command);
            serviceResponse.AdaptResponse<OrganizationResult, GetOrganizationDTO>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationInfo(ApiResponse response, long organizationId, InsertUpdateOrganizationDTO data)
        {
            var command = data.Adapt<UpdateOrganizationInfo>();
            command.Id = organizationId;

            var serviceResponse = await this._organizationService.UpdateOrganization(command);
            serviceResponse.AdaptResponse<OrganizationResult, GetOrganizationDTO>(response);

            return response;
        }
    }
}
