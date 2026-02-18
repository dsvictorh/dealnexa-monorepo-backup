using BusinessLayer.Commands;
using BusinessLayer.Results;
using BusinessLayer.Services;
using DataLayer.Database.Entities;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApi.DataTransferObjects;
using WebApi.Extensions;

namespace WebApi.Handlers
{
    public class OrganizationTeamHandler : IOrganizationTeamHandler
    {
        private readonly IOrganizationTeamService _organizationTeamService;

        public OrganizationTeamHandler(
            IOrganizationTeamService organizationTeamService
        )
        {
            this._organizationTeamService = organizationTeamService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationTeams(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationTeamDto data) 
        {
            var command = claims.Adapt<ListPaginatedOrganizationTeam>();
            data.Adapt(command);

            var serviceResponse = await this._organizationTeamService.ListPaginatedOrganizationTeams(command);
            serviceResponse.AdaptResponse<PaginatedResult<OrganizationTeamResult>, GetPaginatedDto<GetOrganizationTeamDto>>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationTeamDto data)
        {
            var command = claims.Adapt<InsertOrganizationTeam>();
            data.Adapt(command);

            var serviceResponse = await this._organizationTeamService.InsertOrganizationTeam(command);
            serviceResponse.AdaptResponse<OrganizationTeamResult, GetOrganizationTeamDto>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationTeamDto data, int organizationTeamId)
        {
            var command = claims.Adapt<UpdateOrganizationTeam>();
            data.Adapt(command);
            command.OrganizationTeamId = organizationTeamId;

            var serviceResponse = await this._organizationTeamService.UpdateOrganizationTeam(command);

            if (serviceResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return HttpErrors.NotFound(serviceResponse.Messages);
            }

            serviceResponse.AdaptResponse<OrganizationTeamResult, GetOrganizationTeamDto>(response);
            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, int organizationTeamId)
        {
            var command = claims.Adapt<DeleteOrganizationTeam>();
            command.OrganizationTeamId = organizationTeamId;

            var serviceResponse = await this._organizationTeamService.DeleteOrganizationTeam(command);

            if (serviceResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return HttpErrors.NotFound(serviceResponse.Messages);
            }

            serviceResponse.AdaptResponse<OrganizationTeamResult, GetOrganizationTeamDto>(response);

            return response;
        }
    }
}
