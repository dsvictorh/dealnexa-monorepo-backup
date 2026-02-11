using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class OrganizationRepository : IRepository<Organization>
    {
        private readonly MeracqMonolithDb _database;

        public OrganizationRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<Organization> Query
        {
            get
            {
                return this._database.Organization;
            }
        }

        public EntityEntry<Organization> Delete(Organization entity)
        {
            return this._database.Organization.Remove(entity);
        }

        public EntityEntry<Organization> Insert(Organization entity)
        {
            return this._database.Organization.Add(entity);
        }

        public EntityEntry<Organization> Update(Organization entity)
        {
            return this._database.Organization.Update(entity);
        }
    }
}
