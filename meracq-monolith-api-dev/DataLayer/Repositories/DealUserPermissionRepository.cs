using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class DealUserPermissionRepository : IRepository<DealUserPermission>
    {
        private readonly MeracqMonolithDb _database;

        public DealUserPermissionRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<DealUserPermission> Query
        {
            get
            {
                return this._database.DealUserPermission;
            }
        }

        public EntityEntry<DealUserPermission> Delete(DealUserPermission entity)
        {
            return this._database.DealUserPermission.Remove(entity);
        }

        public EntityEntry<DealUserPermission> Insert(DealUserPermission entity)
        {
            return this._database.DealUserPermission.Add(entity);
        }

        public EntityEntry<DealUserPermission> Update(DealUserPermission entity)
        {
            return this._database.DealUserPermission.Update(entity);
        }
    }
}
