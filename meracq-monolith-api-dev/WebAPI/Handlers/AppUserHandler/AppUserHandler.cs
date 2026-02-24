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

            var appUsers = await this._appUserService.ListPaginatedAppUsers(command);
            response.Data = appUsers.Adapt<GetPaginatedDto<GetAppUserDto>>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleGetAppUser(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<GetAppUser>();

            var appUser = await this._appUserService.GetAppUser(command);
            if (appUser == null)
            {
                return HttpErrors.NotFound($"{nameof(AppUserResult).ResultLabel()} does not exist in the system");
            }

            response.Data = appUser.Adapt<GetAppUserDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateAppUserInfo(ApiResponse response, UserAuthorizationClaims claims)
        {
            var command = claims.Adapt<UpdateAppUserInfo>();

            var appUser = await this._appUserService.UpdateAppUserInfo(command);
            response.Data = appUser.Adapt<GetAppUserDto>();

            return response;
        }

        public async Task<ActionResult<ApiResponse>> HandleUpdateAppUserUsername(ApiResponse response, UserAuthorizationClaims claims, UpdateAppUserUsernameDto data)
        {
            var command = claims.Adapt<UpdateAppUserUsername>();
            command.Username = data.Username;

            var appUser = await this._appUserService.UpdateAppUserUsername(command);
            if (appUser == null)
            {
                return HttpErrors.NotFound($"{nameof(AppUserResult).ResultLabel()} does not exist in the system");
            }

            response.Data = appUser.Adapt<GetAppUserDto>();

            return response;
        }
    }
}
