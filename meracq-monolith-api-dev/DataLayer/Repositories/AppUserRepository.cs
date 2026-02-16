using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class AppUserRepository : IRepository<AppUser>
    {
        private readonly MeracqMonolithDb _database;

        public AppUserRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<AppUser> Query
        {
            get
            {
                return this._database.AppUser;
            }
        }

        public EntityEntry<AppUser> Delete(AppUser entity)
        {
            return this._database.AppUser.Remove(entity);
        }

        public EntityEntry<AppUser> Insert(AppUser entity)
        {
            return this._database.AppUser.Add(entity);
        }

        public EntityEntry<AppUser> Update(AppUser entity)
        {
            return this._database.AppUser.Update(entity);
        }
    }
}
