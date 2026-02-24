using BusinessLayer.Commands;
using BusinessLayer.Results;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;
using WebApi.Extensions;
using WebApi.Utils;

namespace WebApi.Handlers
{
    public class OrganizationCompanyTeamHandler : IOrganizationCompanyTeamHandler
    {
        private readonly IOrganizationCompanyTeamService _organizationCompanyTeamService;
        private readonly IOrganizationTeamService _organizationTeamService;

        public OrganizationCompanyTeamHandler(
            IOrganizationCompanyTeamService companyTeamService,
            IOrganizationTeamService organizationTeamService
        )
        {
            this._organizationCompanyTeamService = companyTeamService;
            this._organizationTeamService = organizationTeamService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationCompanyTeams(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<ListOrganizationCompanyTeams>();

            var organizationCompanyTeams = await this._organizationCompanyTeamService.ListOrganizationCompanyTeams(command);
            response.Data = organizationCompanyTeams.Adapt<List<GetOrganizationCompanyTeamDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationCompanyTeam(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationCompanyTeamDto data)
        {
            var command = claims.Adapt<InsertOrganizationCompanyTeam>();
            data.Adapt(command);

            //TODO: Validate organization team inside so that it belongs to the organization
            var getOrganizationTeam = claims.Adapt<GetOrganizationTeam>();
            data.Adapt(getOrganizationTeam);
            var organizationTeam = await this._organizationTeamService.GetOrganizationTeam(getOrganizationTeam);
            if (organizationTeam == null)
            {
                var (organizationTeamKey, organizationTeamLabel) = ValidationField.Set(nameof(command.OrganizationTeamId), ["Id"]);
                response.Messages[organizationTeamKey] = [$"{organizationTeamLabel} does not exist in this {nameof(OrganizationResult).ResultLabel(false)}"];
                response.Success = false;
                return response;
            }

            var organizationCompanyTeamExists = await this._organizationCompanyTeamService.OrganizationCompanyTeamExists(oct => oct.OrganizationCompanyId == command.OrganizationCompanyId && oct.OrganizationTeamId == command.OrganizationTeamId);
            if (organizationCompanyTeamExists)
            {
                var (organizationTeamKey, organizationTeamLabel) = ValidationField.Set(nameof(command.OrganizationTeamId), ["Id"]);
                response.Messages[organizationTeamKey] = [$"{organizationTeamLabel} has already been added to this portfolio company"];
                response.Success = false;
                return response;
            }

            var organizationCompanyTeam = await this._organizationCompanyTeamService.InsertOrganizationCompanyTeam(command);
            organizationCompanyTeam.OrganizationTeam = organizationTeam;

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
                return HttpErrors.NotFound($"{nameof(OrganizationCompanyTeamResult).ResultLabel()} does not exist in this portfolio company");
            }

            response.Data = organizationCompanyTeam.Adapt<GetOrganizationMemberDto>();
            return response;
        }
    }
}
