using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class CompanyTeamRepository : IRepository<CompanyTeam>
    {
        private readonly MeracqMonolithDb _database;

        public CompanyTeamRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<CompanyTeam> Query
        {
            get
            {
                return this._database.CompanyTeam;
            }
        }

        public EntityEntry<CompanyTeam> Delete(CompanyTeam entity)
        {
            return this._database.CompanyTeam.Remove(entity);
        }

        public EntityEntry<CompanyTeam> Insert(CompanyTeam entity)
        {
            return this._database.CompanyTeam.Add(entity);
        }

        public EntityEntry<CompanyTeam> Update(CompanyTeam entity)
        {
            return this._database.CompanyTeam.Update(entity);
        }
    }
}
