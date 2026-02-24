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
    public class OrganizationCompanyMemberHandler : IOrganizationCompanyMemberHandler
    {
        private readonly IOrganizationCompanyMemberService _organizationCompanyMemberService;
        private readonly IOrganizationMemberService _organizationMemberService;

        public OrganizationCompanyMemberHandler(
           IOrganizationCompanyMemberService organizationCompanyMemberService,
           IOrganizationMemberService organizationMemberService
        )
        {
            this._organizationCompanyMemberService = organizationCompanyMemberService;
            this._organizationMemberService = organizationMemberService;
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

            var organizationCompanyMemberExists = await this._organizationCompanyMemberService.OrganizationCompanyMemberExists(ocm => ocm.OrganizationCompanyId == command.OrganizationCompanyId && ocm.OrganizationMemberId == command.OrganizationMemberId);
            if (organizationCompanyMemberExists)
            {
                var (organizationMemberKey, organizationMemberLabel) = ValidationField.Set(nameof(command.OrganizationMemberId), ["Id"]);
                response.Messages[organizationMemberKey] = [$"{organizationMemberLabel} has already been added to this portfolio company"];
                response.Success = false;
                return response;
            }

            var organizationCompanyMember = await this._organizationCompanyMemberService.InsertOrganizationCompanyMember(command, response.Messages);
            if (organizationCompanyMember == null)
            {
                return response.Messages.Count > 0
                    ? HttpErrors.Forbidden(response.Messages)
                    : throw new Exception($"{nameof(OrganizationCompanyMemberResult).ResultLabel()} unexpectedly failed to insert.");
            }

            response.Data = organizationCompanyMember.Adapt<GetOrganizationCompanyMemberDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationCompanyMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationCompanyMemberDto data, int organizationCompanyMemberId)
        {
            var command = claims.Adapt<UpdateOrganizationCompanyMember>();
            data.Adapt(command);
            command.OrganizationCompanyMemberId = organizationCompanyMemberId;

            var organizationCompanyMember = await this._organizationCompanyMemberService.UpdateOrganizationCompanyMember(command);
            if (organizationCompanyMember == null)
            {
                return HttpErrors.NotFound($"{nameof(OrganizationCompanyMemberResult).ResultLabel()} does not exist in this portfolio company");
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
                return HttpErrors.NotFound($"{nameof(OrganizationCompanyMemberResult).ResultLabel()} does not exist in this portfolio company");
            }

            response.Data = organizationCompanyMember.Adapt<GetOrganizationCompanyMemberDto>();

            return response;
        }
    }
}
