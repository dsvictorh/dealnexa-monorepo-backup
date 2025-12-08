using DataLayer.Entity.Models;

namespace DataLayer.Repositories
{
    public interface IRepositoryContext
    {
        IRepository<User> UserRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
