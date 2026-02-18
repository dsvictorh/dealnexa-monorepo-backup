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
    public class CompanyHandler : ICompanyHandler
    {
        private readonly ICompanyService _companyService;

        public CompanyHandler(
           ICompanyService companyService
        )
        {
            this._companyService = companyService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListCompanies(ApiResponse response, UserAuthorizationClaims claims, FilterCompanyDto data)
        {
            var command = claims.Adapt<ListPaginatedCompanies>();
            data.Adapt(command);


            var serviceResponse = await this._companyService.ListPaginatedCompanies(command);
            serviceResponse.AdaptResponse<PaginatedResult<CompanyResult>, GetPaginatedDto<GetCompanyDto>>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleInsertCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateCompanyDto data)
        {
            var command = claims.Adapt<InsertCompany>();
            data.Adapt(command);

            var serviceResponse = await this._companyService.InsertCompany(command);
            serviceResponse.AdaptResponse<CompanyResult, GetCompanyDto>(response);

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateCompany(ApiResponse response, UserAuthorizationClaims claims, InsertUpdateCompanyDto data)
        {
            var command = claims.Adapt<UpdateCompany>();
            data.Adapt(command);

            var serviceResponse = await this._companyService.UpdateCompany(command);
            //TODO: create a better mapping structure for status codes to not explicitly ask for codes
            if (serviceResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return HttpErrors.NotFound(serviceResponse.Messages);
            }

            if (serviceResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return HttpErrors.Forbidden(serviceResponse.Messages);
            }

            serviceResponse.AdaptResponse<CompanyResult, GetCompanyDto>(response);
            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleDeleteCompany(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<DeleteCompany>();

            var serviceResponse = await this._companyService.DeleteCompany(command);
            //TODO: create a better mapping structure for status codes to not explicitly ask for codes
            if (serviceResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return HttpErrors.NotFound(serviceResponse.Messages);
            }

            if (serviceResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                return HttpErrors.Forbidden(serviceResponse.Messages);
            }

            serviceResponse.AdaptResponse<CompanyResult, GetCompanyDto>(response);
            return response;
        }
    }
}
