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

            var organizationTeams = await this._organizationTeamService.ListPaginatedOrganizationTeams(command);
            response.Data = organizationTeams.Adapt<GetPaginatedDto<GetOrganizationTeamDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleGetOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, int organizationTeamId)
        {
            var command = claims.Adapt<GetOrganizationTeam>();
            command.OrganizationTeamId = organizationTeamId;

            var organizationTeam = await this._organizationTeamService.GetOrganizationTeam(command);

            response.Data = organizationTeam.Adapt<GetOrganizationTeamDto>();
            response.Success = true;
            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationTeamDto data)
        {
            var command = claims.Adapt<InsertOrganizationTeam>();
            data.Adapt(command);

            var organizationTeam = await this._organizationTeamService.InsertOrganizationTeam(command);
            response.Data = organizationTeam.Adapt<GetOrganizationTeamDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationTeamDto data, int organizationTeamId)
        {
            var command = claims.Adapt<UpdateOrganizationTeam>();
            data.Adapt(command);
            command.OrganizationTeamId = organizationTeamId;

            var organizationTeam = await this._organizationTeamService.UpdateOrganizationTeam(command);
            if (organizationTeam == null)
            {
                return HttpErrors.NotFound($"{nameof(OrganizationTeamResult).ResultLabel()} does not exist in this {nameof(OrganizationResult).ResultLabel(false)}");
            }

            response.Data = organizationTeam.Adapt<GetOrganizationTeamDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationTeam(ApiResponse response, UserAuthorizationClaims claims, int organizationTeamId)
        {
            var command = claims.Adapt<DeleteOrganizationTeam>();
            command.OrganizationTeamId = organizationTeamId;

            var organizationTeam = await this._organizationTeamService.DeleteOrganizationTeam(command);
            if (organizationTeam == null)
            {
                return HttpErrors.NotFound($"{nameof(OrganizationTeamResult).ResultLabel()} does not exist in this {nameof(OrganizationResult).ResultLabel(false)}");
            }

            response.Data = organizationTeam.Adapt<GetOrganizationTeamDto>();

            return response;
        }
    }
}
