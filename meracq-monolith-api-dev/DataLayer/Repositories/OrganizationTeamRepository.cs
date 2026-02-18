using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class OrganizationTeamRepository : IRepository<OrganizationTeam>
    {
        private readonly MeracqMonolithDb _database;

        public OrganizationTeamRepository(MeracqMonolithDb database)
        {
            _database = database;
        }

        public IQueryable<OrganizationTeam> Query
        {
            get
            {
                return _database.OrganizationTeam;
            }
        }

        public EntityEntry<OrganizationTeam> Delete(OrganizationTeam entity)
        {
            return _database.OrganizationTeam.Remove(entity);
        }

        public EntityEntry<OrganizationTeam> Insert(OrganizationTeam entity)
        {
            return _database.OrganizationTeam.Add(entity);
        }

        public EntityEntry<OrganizationTeam> Update(OrganizationTeam entity)
        {
            return _database.OrganizationTeam.Update(entity);
        }
    }
}
