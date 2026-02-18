using BusinessLayer.Commands;
using BusinessLayer.Results;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using System.Net;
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
            serviceResponse.AdaptResponse<ListResult<UserOrganizationResult>, List<GetUserOrganizationDto>>(response);

            return response;
        }
        
        public async Task<ActionResult<ApiResponse>> HandleInsertOrganization(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationDto data)
        {
            var command = claims.Adapt<InsertOrganization>();
            data.Adapt(command);

            var serviceResponse = await this._organizationService.InsertOrganization(command);
            serviceResponse.AdaptResponse<UserOrganizationResult, GetUserOrganizationDto>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationInfo(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationDto data)
        {
            var command = claims.Adapt<UpdateOrganization>();
            data.Adapt(command);

            var serviceResponse = await this._organizationService.UpdateOrganization(command);
            //TODO: create a better mapping structure for status codes to not explicitly ask for codes
            if (serviceResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return HttpErrors.NotFound(serviceResponse.Messages);
            }

            serviceResponse.AdaptResponse<UserOrganizationResult, GetUserOrganizationDto>(response);
            return response;
        }
    }
}
