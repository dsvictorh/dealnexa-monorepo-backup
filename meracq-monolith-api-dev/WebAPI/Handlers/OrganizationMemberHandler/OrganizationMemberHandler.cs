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
                var (appUserKey, appUserLabel) = ValidationField.Set(nameof(data.AppUserId), ["App", "Id"]);
                response.Messages[appUserKey] = [$"{appUserLabel} does not exist in the system"];
                response.Success = false;
                return response;
            }

            var organizationMemberExists = await this._organizationMemberService.OrganizationMemberExists(om => om.OrganizationId == command.OrganizationId && om.AppUserId == appUser.Id);
            if (organizationMemberExists)
            {
                var (appUserKey, appUserLabel) = ValidationField.Set(nameof(data.AppUserId), ["App", "Id"]);
                response.Messages[appUserKey] = [$"{appUserLabel} is already a member in this {nameof(OrganizationResult).ResultLabel(false)}"];
                response.Success = false;
                return response;
            }

            var organizationMember = await this._organizationMemberService.InsertOrganizationMember(command);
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
                    : HttpErrors.NotFound($"{nameof(OrganizationMemberResult).ResultLabel()} does not exist in the system");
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
                    : HttpErrors.NotFound($"{nameof(OrganizationMemberResult).ResultLabel()} does not exist in the system");
            }

            response.Data = organizationMember.Adapt<GetOrganizationMemberDto>();
            return response;
        }
    }
}
