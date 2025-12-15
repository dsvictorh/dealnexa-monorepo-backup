using DataLayer.Entity;
using DataLayer.Entity.Models;

namespace DataLayer.Repositories
{
    internal class RepositoryContext : IRepositoryContext
    {
        private readonly MeracqMonolithDB _database;

        public IRepository<User> UserRepository { get; }

        public RepositoryContext(MeracqMonolithDB database)
        {
            this._database = database;
            this.UserRepository = new UserRepository(database);
        }

        public Task<int> SaveChangesAsync()
        {
            return this._database.SaveChangesAsync();
        }
    }
}
