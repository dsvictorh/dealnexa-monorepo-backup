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
    public class OrganizationTeamMemberHandler : IOrganizationTeamMemberHandler
    {
        private readonly IOrganizationTeamMemberService _organizationTeamMemberService;
        private readonly IOrganizationMemberService _organizationMemberService;

        public OrganizationTeamMemberHandler(
            IOrganizationTeamMemberService organizationTeamMemberService,
            IOrganizationMemberService organizationMemberService
        )
        {
            this._organizationTeamMemberService = organizationTeamMemberService;
            this._organizationMemberService = organizationMemberService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationTeamMembers(ApiResponse response, UserAuthorizationClaims claims, FilterPaginatedDto data, int organizationTeamId)
        {
            var command = claims.Adapt<ListPaginatedOrganizationTeamMembers>();
            data.Adapt(command);
            command.OrganizationTeamId = organizationTeamId;

            var organizationTeamMember = await this._organizationTeamMemberService.ListPaginatedOrganizationTeamMembers(command);
            response.Data = organizationTeamMember.Adapt<GetPaginatedDto<GetOrganizationTeamMemberDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationTeamMember(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationTeamMemberDto data, int organizationTeamId)
        {
            var command = claims.Adapt<InsertOrganizationTeamMember>();
            data.Adapt(command);
            command.OrganizationTeamId = organizationTeamId;

            var organizationTeamMemberExists = await this._organizationTeamMemberService
                .OrganizationTeamMemberExists(otm => otm.OrganizationTeamId == command.OrganizationTeamId 
                    && otm.OrganizationMemberId == command.OrganizationMemberId);

            if (organizationTeamMemberExists)
            {
                var (organizationMemberKey, organizationMemberLabel) = ValidationField.Set(nameof(command.OrganizationMemberId), ["Id"]);
                response.Messages[organizationMemberKey] = [$"{organizationMemberLabel} is already assigned to this team"];
                response.Success = false;
                return response;
            }

            var organizationTeamMember = await this._organizationTeamMemberService.InsertOrganizationTeamMember(command, response.Messages);
            if (organizationTeamMember == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : throw new Exception($"{nameof(OrganizationCompanyMemberResult).ResultLabel()} unexpectedly failed to insert.");
            }

            response.Data = organizationTeamMember.Adapt<GetOrganizationTeamMemberDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationTeamMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationTeamMemberDto data, int organizationTeamId, int organizationTeamMemberId)
        {
            var command = claims.Adapt<UpdateOrganizationTeamMember>();
            data.Adapt(command);
            command.OrganizationTeamMemberId = organizationTeamMemberId;
            command.OrganizationTeamId = organizationTeamId;

            var organizationTeamMember = await this._organizationTeamMemberService.UpdateOrganizationTeamMember(command);
            if (organizationTeamMember == null)
            {
                return HttpErrors.NotFound($"{nameof(OrganizationTeamMemberResult).ResultLabel()} does not exist in this {nameof(OrganizationResult).ResultLabel(false)}");
            }

            response.Data = organizationTeamMember.Adapt<GetOrganizationTeamMemberDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationTeamMember(ApiResponse response, UserAuthorizationClaims claims, int organizationTeamId, int organizationTeamMemberId)
        {
            var command = claims.Adapt<DeleteOrganizationTeamMember>();
            command.OrganizationTeamMemberId = organizationTeamMemberId;
            command.OrganizationTeamId = organizationTeamId;

            var organizationTeamMember = await this._organizationTeamMemberService.DeleteOrganizationTeamMember(command);
            if (organizationTeamMember == null)
            {
                return HttpErrors.NotFound($"{nameof(OrganizationTeamMemberResult).ResultLabel()} does not exist in this {nameof(OrganizationResult).ResultLabel(false)}");
            }

            response.Data = organizationTeamMember.Adapt<GetOrganizationTeamMemberDto>();

            return response;
        }
    }
}
