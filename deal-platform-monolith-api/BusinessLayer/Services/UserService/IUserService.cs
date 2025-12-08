using DataLayer.Entity.Models;

namespace BusinessLayer.Services
{
    public interface IUserService
    {
        Task<ServiceResult> AddNewUser(User entity);
    }
}
