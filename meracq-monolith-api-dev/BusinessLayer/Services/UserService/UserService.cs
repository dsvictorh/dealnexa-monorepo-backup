using DataLayer.Entity.Models;
using DataLayer.Repositories;

namespace BusinessLayer.Services
{
    internal class UserService : IUserService
    {
        private readonly IRepositoryContext _context;

        public UserService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<ServiceResult> AddNewUser(User entity)
        {
            var result = new ServiceResult();

            if (this._context.UserRepository.Query.Any(u => u.Id == entity.Id))
            {
                result.Errors.Add($"User id {entity.Id} already exists in the database");
                result.Success = false;
                return result;
            }

            this._context.UserRepository.Insert(entity);
            await this._context.SaveChangesAsync();

            return result;
        }
    }
}
