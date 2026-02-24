using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class DealRepository : IRepository<Deal>
    {
        private readonly MeracqMonolithDb _database;

        public DealRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<Deal> Query
        {
            get
            {
                return this._database.Deal;
            }
        }

        public EntityEntry<Deal> Delete(Deal entity)
        {
            return this._database.Deal.Remove(entity);
        }

        public EntityEntry<Deal> Insert(Deal entity)
        {
            return this._database.Deal.Add(entity);
        }

        public EntityEntry<Deal> Update(Deal entity)
        {
            return this._database.Deal.Update(entity);
        }
    }
}
