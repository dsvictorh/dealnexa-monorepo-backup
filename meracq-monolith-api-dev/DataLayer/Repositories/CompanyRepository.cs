using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class CompanyRepository : IRepository<Company>
    {
        private readonly MeracqMonolithDb _database;

        public CompanyRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<Company> Query
        {
            get
            {
                return this._database.Company;
            }
        }

        public EntityEntry<Company> Delete(Company entity)
        {
            return this._database.Company.Remove(entity);
        }

        public EntityEntry<Company> Insert(Company entity)
        {
            return this._database.Company.Add(entity);
        }

        public EntityEntry<Company> Update(Company entity)
        {
            return this._database.Company.Update(entity);
        }
    }
}
