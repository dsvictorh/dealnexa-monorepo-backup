using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class OrganizationCompanyTeamRepository : IRepository<OrganizationCompanyTeam>
    {
        private readonly MeracqMonolithDb _database;

        public OrganizationCompanyTeamRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<OrganizationCompanyTeam> Query
        {
            get
            {
                return this._database.OrganizationCompanyTeam;
            }
        }

        public EntityEntry<OrganizationCompanyTeam> Delete(OrganizationCompanyTeam entity)
        {
            return this._database.OrganizationCompanyTeam.Remove(entity);
        }

        public EntityEntry<OrganizationCompanyTeam> Insert(OrganizationCompanyTeam entity)
        {
            return this._database.OrganizationCompanyTeam.Add(entity);
        }

        public EntityEntry<OrganizationCompanyTeam> Update(OrganizationCompanyTeam entity)
        {
            return this._database.OrganizationCompanyTeam.Update(entity);
        }
    }
}
