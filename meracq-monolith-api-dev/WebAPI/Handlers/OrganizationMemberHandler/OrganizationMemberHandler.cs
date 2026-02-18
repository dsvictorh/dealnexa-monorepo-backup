using BusinessLayer.Commands;
using BusinessLayer.Results;
using BusinessLayer.Services;
using Mapster;
using Meracq.Net.Sdk.Auth;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApi.DataTransferObjects;
using WebApi.Extensions;

namespace WebApi.Handlers
{
    public class OrganizationMemberHandler : IOrganizationMemberHandler
    {
        private readonly IOrganizationMemberService _organizationMemberService;

        public OrganizationMemberHandler(
           IOrganizationMemberService organizationMemberService
        )
        {
            this._organizationMemberService = organizationMemberService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationMembers(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationMemberDto data)
        {
            var command = claims.Adapt<ListPaginatedOrganizationMembers>();
            data.Adapt(command);


            var serviceResponse = await this._organizationMemberService.ListPaginatedOrganizationMembers(command);
            serviceResponse.AdaptResponse<PaginatedResult<OrganizationMemberResult>, GetPaginatedDto<GetOrganizationMemberDto>>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, InsertOrganizationMemberDto data)
        {
            var command = claims.Adapt<InsertOrganizationMember>();
            data.Adapt(command);

            var serviceResponse = await this._organizationMemberService.InsertOrganizationMember(command);
            serviceResponse.AdaptResponse<OrganizationMemberResult, GetOrganizationMemberDto>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, UpdateOrganizationMemberDto data, int organizationMemberId)
        {
            var command = claims.Adapt<UpdateOrganizationMember>();
            data.Adapt(command);
            command.OrganizationMemberId = organizationMemberId;

            var serviceResponse = await this._organizationMemberService.UpdateOrganizationMember(command);
            //TODO: create a better mapping structure for status codes to not explicitly ask for codes
            if (serviceResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return HttpErrors.NotFound(serviceResponse.Messages);
            }

            if (serviceResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return HttpErrors.Forbidden(serviceResponse.Messages);
            }

            serviceResponse.AdaptResponse<OrganizationMemberResult, GetOrganizationMemberDto>(response);
            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationMember(ApiResponse response, UserAuthorizationClaims claims, int organizationMemberId)
        {
            var command = claims.Adapt<DeleteOrganizationMember>();
            command.OrganizationMemberId = organizationMemberId;

            var serviceResponse = await this._organizationMemberService.DeleteOrganizationMember(command);
            //TODO: create a better mapping structure for status codes to not explicitly ask for codes
            if (serviceResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return HttpErrors.NotFound(serviceResponse.Messages);
            }

            if (serviceResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return HttpErrors.Forbidden(serviceResponse.Messages);
            }

            serviceResponse.AdaptResponse<OrganizationMemberResult, GetOrganizationMemberDto>(response);
            return response;
        }
    }
}
