
using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class OrganizationTeamMemberRepository : IRepository<OrganizationTeamMember>
    {
        private readonly MeracqMonolithDb _database;

        public OrganizationTeamMemberRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<OrganizationTeamMember> Query
        {
            get
            {
                return this._database.OrganizationTeamMember;
            }
        }

        public EntityEntry<OrganizationTeamMember> Delete(OrganizationTeamMember entity)
        {
            return this._database.OrganizationTeamMember.Remove(entity);
        }

        public EntityEntry<OrganizationTeamMember> Insert(OrganizationTeamMember entity)
        {
            return this._database.OrganizationTeamMember.Add(entity);
        }

        public EntityEntry<OrganizationTeamMember> Update(OrganizationTeamMember entity)
        {
            return this._database.OrganizationTeamMember.Update(entity);
        }
    }
}
