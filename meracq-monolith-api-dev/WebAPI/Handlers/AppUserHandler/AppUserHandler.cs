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
    public class AppUserHandler : IAppUserHandler
    {
        private readonly IAppUserService _appUserService;

        public AppUserHandler(
           IAppUserService appUserService
        )
        {
            this._appUserService = appUserService;
        }

        public async Task<ActionResult<ApiResponse>> HandleListAppUsers(ApiResponse response, FilterAppUserDto data)
        {
            var command = data.Adapt<ListPaginatedAppUsers>();

            var serviceResponse = await this._appUserService.ListPaginatedAppUsers(command);
            serviceResponse.AdaptResponse<PaginatedResult<AppUserResult>, GetPaginatedDto<GetAppUserDto>>(response);

            return response;
        }
    }
}
