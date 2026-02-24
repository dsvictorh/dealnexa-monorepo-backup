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
    public class OrganizationCompanyHandler : IOrganizationCompanyHandler
    {
        private readonly IOrganizationCompanyService _organizationCompanyService;

        public OrganizationCompanyHandler(
           IOrganizationCompanyService organizationCompanyService
        )
        {
            this._organizationCompanyService = organizationCompanyService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListOrganizationCompanies(ApiResponse response, UserAuthorizationClaims claims, FilterOrganizationCompanyDto data)
        {
            var command = claims.Adapt<ListPaginatedOrganizationCompanies>();
            data.Adapt(command);

            var organizationCompanies = await this._organizationCompanyService.ListPaginatedOrganizationCompanies(command);
            response.Data = organizationCompanies.Adapt<GetPaginatedDto<GetOrganizationCompanyDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleGetOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyId)
        {
            var command = claims.Adapt<GetOrganizationCompany>();
            command.OrganizationCompanyId = organizationCompanyId;

            var organizationCompany = await this._organizationCompanyService.GetOrganizationCompany(command);
            if (organizationCompany == null)
            { 
                return HttpErrors.NotFound($"Portfolio company does not exist in {nameof(OrganizationResult).ResultLabel()}");
            }

            response.Data = organizationCompany.Adapt<GetOrganizationCompanyDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationCompanyDto data)
        {
            var command = claims.Adapt<InsertOrganizationCompany>();
            data.Adapt(command);

            var organizationCompany = await this._organizationCompanyService.InsertOrganizationCompany(command);
            response.Data = organizationCompany.Adapt<GetOrganizationCompanyDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateOrganizationCompanyDto data, int organizationCompanyId)
        {
            var command = claims.Adapt<UpdateOrganizationCompany>();
            data.Adapt(command);
            command.OrganizationCompanyId = organizationCompanyId;

            var organizationCompany = await this._organizationCompanyService.UpdateOrganizationCompany(command);
            if (organizationCompany == null)
            {
                return HttpErrors.NotFound($"Portfolio company does not exist in {nameof(OrganizationResult).ResultLabel()}");
            }

            response.Data = organizationCompany.Adapt<GetOrganizationCompanyDto>();
            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteOrganizationCompany(ApiResponse response, UserAuthorizationClaims claims, int organizationCompanyId)
        {
            var command = claims.Adapt<DeleteOrganizationCompany>();
            command.OrganizationCompanyId = organizationCompanyId;

            var organizationCompany = await this._organizationCompanyService.DeleteOrganizationCompany(command);
            if (organizationCompany == null)
            {
                return HttpErrors.NotFound($"Portfolio company does not exist in {nameof(OrganizationResult).ResultLabel()}");
            }

            response.Data = organizationCompany.Adapt<GetOrganizationCompanyDto>();
            return response;
        }
    }
}
