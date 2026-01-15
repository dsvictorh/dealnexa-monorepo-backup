using BusinessLayer.Services;
using DataLayer.Entity.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DataTransferObjects;

namespace WebAPI.Handlers
{
    public class UserHandler : IUserHandler
    {
        private readonly IUserService _userService;

        public UserHandler(
           IUserService userService
        )
        {
            this._userService = userService;
        }

        public async Task<ActionResult<APIResponse>> HandleAddNewUser(APIResponse response, AddNewUserDTO data)
        {
            var entity = data.Adapt<User>();
            var result = await this._userService.AddNewUser(entity);
            response.Success = result.Success;
            response.Messages = result.Errors;
            response.Data = entity.Adapt<GetUserDTO>();
            return response;
        }
    }
}
