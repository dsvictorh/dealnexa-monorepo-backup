using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class OrganizationCompanyRepository : IRepository<OrganizationCompany>
    {
        private readonly MeracqMonolithDb _database;

        public OrganizationCompanyRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<OrganizationCompany> Query
        {
            get
            {
                return this._database.OrganizationCompany;
            }
        }

        public EntityEntry<OrganizationCompany> Delete(OrganizationCompany entity)
        {
            return this._database.OrganizationCompany.Remove(entity);
        }

        public EntityEntry<OrganizationCompany> Insert(OrganizationCompany entity)
        {
            return this._database.OrganizationCompany.Add(entity);
        }

        public EntityEntry<OrganizationCompany> Update(OrganizationCompany entity)
        {
            return this._database.OrganizationCompany.Update(entity);
        }
    }
}
