using BusinessLayer.Commands;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public class OrganizationCompanyMemberHandler : IOrganizationCompanyMemberHandler
    {
        private readonly IOrganizationCompanyMemberService _organizationCompanyMemberService;

        public OrganizationCompanyMemberHandler(
           IOrganizationCompanyMemberService organizationCompanyMemberService
        )
        {
            this._organizationCompanyMemberService = organizationCompanyMemberService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationCompanyMembers(ApiResponse response, UserAuthorizationClaims claims, FilterPaginatedDto data)
        {
            var command = claims.Adapt<ListAuthorizedPaginatedCommand>();
            data.Adapt(command);

            var organizationCompanyMembers = await this._organizationCompanyMemberService.ListPaginatedOrganizationCompanyMembers(command);
            response.Data = organizationCompanyMembers.Adapt<GetPaginatedDto<GetOrganizationCompanyMemberDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationCompanyMember(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationCompanyMemberDto data)
        {
            var command = claims.Adapt<InsertOrganizationCompanyMember>();
            data.Adapt(command);

            var organizationCompanyMember = await this._organizationCompanyMemberService.InsertOrganizationCompanyMember(command, response.Messages);
            if (organizationCompanyMember == null)
            {
                return HttpErrors.Forbidden(response.Messages);
            }

            response.Data = organizationCompanyMember.Adapt<GetOrganizationCompanyMemberDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationCompanyMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationCompanyMemberDto data, int organizationCompanyMemberId)
        {
            var command = claims.Adapt<UpdateOrganizationCompanyMember>();
            data.Adapt(command);
            command.OrganizationCompanyMemberId = organizationCompanyMemberId;

            var organizationCompanyMember = await this._organizationCompanyMemberService.UpdateOrganizationCompanyMember(command, response.Messages);
            if (organizationCompanyMember == null)
            {
                return HttpErrors.NotFound("User does not exist");
            }

            response.Data = organizationCompanyMember.Adapt<GetOrganizationCompanyMemberDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationCompanyMember(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyMemberId)
        {
            var command = claims.Adapt<DeleteOrganizationCompanyMember>();
            command.OrganizationCompanyMemberId = organizationCompanyMemberId;

            var organizationCompanyMember = await this._organizationCompanyMemberService.DeleteOrganizationCompanyMember(command);
            if (organizationCompanyMember == null)
            {
                return HttpErrors.NotFound("User does not exist");
            }

            response.Data = organizationCompanyMember.Adapt<GetOrganizationCompanyMemberDto>();

            return response;
        }
    }
}
