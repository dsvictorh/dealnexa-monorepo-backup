using BusinessLayer.Commands;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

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
            var command = claims.Adapt<AuthorizeCommand>();

            var organizations = await this._organizationService.ListUserOrganizations(command);
            response.Data = organizations.Adapt<List<GetUserOrganizationDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganization(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationDto data)
        {
            var command = claims.Adapt<InsertOrganization>();
            data.Adapt(command);

            var organizationUrlExists = await this._organizationService.OrganizationExists(o => o.Url == command.Url);
            if (organizationUrlExists)
            {
                response.Messages[nameof(command.Url)] = [$"Organization with url {command.Url} already exists"];
                response.Success = false;
                return response;
            }

            var organization = await this._organizationService.InsertOrganization(command);
            response.Data = organization.Adapt<GetOrganizationDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationInfo(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationDto data)
        {
            var command = claims.Adapt<UpdateOrganization>();
            data.Adapt(command);

            var organizationUrlExists = await this._organizationService.OrganizationExists(o => o.Url == command.Url && o.Id != claims.OrganizationId);
            if (organizationUrlExists)
            {
                response.Messages[nameof(data.Url)] = [$"Organization with url {data.Url} already exists"];
                response.Success = false;
                return response;
            }

            var organization = await this._organizationService.UpdateOrganization(command);
            response.Data = organization.Adapt<GetOrganizationDto>();

            return response;
        }
    }
}
