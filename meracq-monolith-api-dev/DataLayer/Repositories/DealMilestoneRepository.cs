using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class DealMilestoneRepository : IRepository<DealMilestone>
    {
        private readonly MeracqMonolithDb _database;

        public DealMilestoneRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<DealMilestone> Query
        {
            get
            {
                return this._database.DealMilestone;
            }
        }

        public EntityEntry<DealMilestone> Delete(DealMilestone entity)
        {
            return this._database.DealMilestone.Remove(entity);
        }

        public EntityEntry<DealMilestone> Insert(DealMilestone entity)
        {
            return this._database.DealMilestone.Add(entity);
        }

        public EntityEntry<DealMilestone> Update(DealMilestone entity)
        {
            return this._database.DealMilestone.Update(entity);
        }
    }
}
