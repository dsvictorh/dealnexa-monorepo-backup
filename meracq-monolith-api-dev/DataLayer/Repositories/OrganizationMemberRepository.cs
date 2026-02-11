using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class OrganizationMemberRepository : IRepository<OrganizationMember>
    {
        private readonly MeracqMonolithDb _database;

        public OrganizationMemberRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<OrganizationMember> Query
        {
            get
            {
                return this._database.OrganizationMember;
            }
        }

        public EntityEntry<OrganizationMember> Delete(OrganizationMember entity)
        {
            return this._database.OrganizationMember.Remove(entity);
        }

        public EntityEntry<OrganizationMember> Insert(OrganizationMember entity)
        {
            return this._database.OrganizationMember.Add(entity);
        }

        public EntityEntry<OrganizationMember> Update(OrganizationMember entity)
        {
            return this._database.OrganizationMember.Update(entity);
        }
    }
}
