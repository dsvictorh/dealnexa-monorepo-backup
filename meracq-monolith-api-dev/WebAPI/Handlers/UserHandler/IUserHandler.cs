using Microsoft.AspNetCore.Mvc;
using WebAPI.DataTransferObjects;

namespace WebAPI.Handlers
{
    public interface IUserHandler
    {
        Task<ActionResult<APIResponse>> HandleAddNewUser(APIResponse response, AddNewUserDTO data);
    }
}
