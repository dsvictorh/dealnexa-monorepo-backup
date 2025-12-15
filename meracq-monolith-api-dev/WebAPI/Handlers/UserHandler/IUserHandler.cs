using WebAPI.DataTransferObjects;

namespace WebAPI.Handlers
{
    public interface IUserHandler
    {
        Task HandleAddNewUser(APIResponse response, AddNewUserDTO data);
    }
}
