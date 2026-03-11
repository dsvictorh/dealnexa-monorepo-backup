using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class DealTaskRepository : IRepository<DealTask>
    {
        private readonly MeracqMonolithDb _database;

        public DealTaskRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<DealTask> Query
        {
            get
            {
                return this._database.DealTask;
            }
        }

        public EntityEntry<DealTask> Delete(DealTask entity)
        {
            return this._database.DealTask.Remove(entity);
        }

        public EntityEntry<DealTask> Insert(DealTask entity)
        {
            return this._database.DealTask.Add(entity);
        }

        public EntityEntry<DealTask> Update(DealTask entity)
        {
            return this._database.DealTask.Update(entity);
        }
    }
}
