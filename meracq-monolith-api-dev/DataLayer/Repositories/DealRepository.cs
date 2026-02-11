using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class DealUserRepository : IRepository<DealUser>
    {
        private readonly MeracqMonolithDb _database;

        public DealUserRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<DealUser> Query
        {
            get
            {
                return this._database.DealUser;
            }
        }

        public EntityEntry<DealUser> Delete(DealUser entity)
        {
            return this._database.DealUser.Remove(entity);
        }

        public EntityEntry<DealUser> Insert(DealUser entity)
        {
            return this._database.DealUser.Add(entity);
        }

        public EntityEntry<DealUser> Update(DealUser entity)
        {
            return this._database.DealUser.Update(entity);
        }
    }
}
