using BusinessLayer.Commands;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public class OrganizationTeamMemberHandler : IOrganizationTeamMemberHandler
    {
        private readonly IOrganizationTeamMemberService _organizationTeamMemberService;

        public OrganizationTeamMemberHandler(
            IOrganizationTeamMemberService organizationTeamMemberService
        )
        {
            this._organizationTeamMemberService = organizationTeamMemberService;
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

            var organizationTeamMember = await this._organizationTeamMemberService.InsertOrganizationTeamMember(command, response.Messages);
            if (organizationTeamMember == null)
            {
                return HttpErrors.Forbidden(response.Messages);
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
                return HttpErrors.NotFound("Team member does not exist");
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
                return HttpErrors.NotFound("Team member does not exist");
            }

            response.Data = organizationTeamMember.Adapt<GetOrganizationTeamMemberDto>();

            return response;
        }
    }
}
