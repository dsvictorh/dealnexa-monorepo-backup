using BusinessLayer.Commands;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public class OrganizationCompanyTeamHandler : IOrganizationCompanyTeamHandler
    {
        private readonly IOrganizationCompanyTeamService _organizationCompanyTeamService;

        public OrganizationCompanyTeamHandler(
            IOrganizationCompanyTeamService companyTeamService
        )
        {
            this._organizationCompanyTeamService = companyTeamService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationCompanyTeams(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<AuthorizeCommand>();

            var organizationCompanyTeams = await this._organizationCompanyTeamService.ListOrganizationCompanyTeams(command);
            response.Data = organizationCompanyTeams.Adapt<List<GetOrganizationCompanyTeamDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationCompanyTeam(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationCompanyTeamDto data)
        {
            var command = claims.Adapt<InsertOrganizationCompanyTeam>();
            data.Adapt(command);

            var organizationCompanyTeam = await this._organizationCompanyTeamService.InsertOrganizationCompanyTeam(command, response.Messages);
            if (organizationCompanyTeam == null)
            {
                return HttpErrors.Forbidden(response.Messages);
            }

            response.Data = organizationCompanyTeam.Adapt<GetOrganizationCompanyTeamDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationCompanyTeam(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyTeamId)
        {
            var command = claims.Adapt<DeleteOrganizationCompanyTeam>();
            command.OrganizationCompanyTeamId = organizationCompanyTeamId;

            var organizationCompanyTeam = await this._organizationCompanyTeamService.DeleteOrganizationCompanyTeam(command);
            if (organizationCompanyTeam == null)
            {
                return HttpErrors.NotFound("Team does not exist");
            }

            response.Data = organizationCompanyTeam.Adapt<GetOrganizationMemberDto>();
            return response;
        }
    }
}
