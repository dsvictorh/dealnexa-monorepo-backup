using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class OrganizationCompanyMemberRepository : IRepository<OrganizationCompanyMember>
    {
        private readonly MeracqMonolithDb _database;

        public OrganizationCompanyMemberRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<OrganizationCompanyMember> Query
        {
            get
            {
                return this._database.OrganizationCompanyMember;
            }
        }

        public EntityEntry<OrganizationCompanyMember> Delete(OrganizationCompanyMember entity)
        {
            return this._database.OrganizationCompanyMember.Remove(entity);
        }

        public EntityEntry<OrganizationCompanyMember> Insert(OrganizationCompanyMember entity)
        {
            return this._database.OrganizationCompanyMember.Add(entity);
        }

        public EntityEntry<OrganizationCompanyMember> Update(OrganizationCompanyMember entity)
        {
            return this._database.OrganizationCompanyMember.Update(entity);
        }
    }
}
