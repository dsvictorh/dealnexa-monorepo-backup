using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    internal class CompanyMemberRepository : IRepository<CompanyMember>
    {
        private readonly MeracqMonolithDb _database;

        public CompanyMemberRepository(MeracqMonolithDb database)
        {
            this._database = database;
        }

        public IQueryable<CompanyMember> Query
        {
            get
            {
                return this._database.CompanyMember;
            }
        }

        public EntityEntry<CompanyMember> Delete(CompanyMember entity)
        {
            return this._database.CompanyMember.Remove(entity);
        }

        public EntityEntry<CompanyMember> Insert(CompanyMember entity)
        {
            return this._database.CompanyMember.Add(entity);
        }

        public EntityEntry<CompanyMember> Update(CompanyMember entity)
        {
            return this._database.CompanyMember.Update(entity);
        }
    }
}
