using BusinessLayer.Commands;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApi.DataTransferObjects;

namespace WebApi.Handlers
{
    public class OrganizationMemberHandler : IOrganizationMemberHandler
    {
        private readonly IOrganizationMemberService _organizationMemberService;
        private readonly IAppUserService _appUserService;

        public OrganizationMemberHandler(
           IOrganizationMemberService organizationMemberService,
           IAppUserService appUserService
        )
        {
            this._organizationMemberService = organizationMemberService;
            this._appUserService = appUserService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationMembers(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationMemberDto data)
        {
            var command = claims.Adapt<ListPaginatedOrganizationMembers>();
            data.Adapt(command);

            var organizationMembers = await this._organizationMemberService.ListPaginatedOrganizationMembers(command);
            response.Data = organizationMembers.Adapt<GetPaginatedDto<GetOrganizationMemberDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationMemberDto data)
        {
            var command = claims.Adapt<InsertOrganizationMember>();
            data.Adapt(command);

            var getAppUser = data.Adapt<GetAppUser>();
            var appUser = await this._appUserService.GetAppUser(getAppUser);
            if (appUser == null)
            {
                response.Messages[nameof(data.AppUserId)] = ["User does not exist"];
                response.Success = false;
                return response;
            }

            var organizationMember = await this._organizationMemberService.InsertOrganizationMember(command, response.Messages);
            if (organizationMember == null)
            {
                return HttpErrors.Forbidden(response.Messages);
            }
            
            organizationMember.AppUser = appUser;
            response.Data = organizationMember.Adapt<GetOrganizationMemberDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationMemberDto data, int organizationMemberId)
        {
            var command = claims.Adapt<UpdateOrganizationMember>();
            data.Adapt(command);
            command.OrganizationMemberId = organizationMemberId;

            var organizationMember = await this._organizationMemberService.UpdateOrganizationMember(command, response.Messages);
            if (organizationMember == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound($"User does not exist");
            }

            response.Data = organizationMember.Adapt<GetOrganizationMemberDto>();
            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, int organizationMemberId)
        {
            var command = claims.Adapt<DeleteOrganizationMember>();
            command.OrganizationMemberId = organizationMemberId;

            var organizationMember = await this._organizationMemberService.DeleteOrganizationMember(command, response.Messages);
            if (organizationMember == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : HttpErrors.NotFound("User does not exist");
            }

            response.Data = organizationMember.Adapt<GetOrganizationMemberDto>();
            return response;
        }
    }
}
