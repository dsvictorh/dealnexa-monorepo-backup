using DataLayer.Database;
using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace DataLayer.Repositories
{
    internal class RepositoryContext : IRepositoryContext
    {
        private readonly MeracqMonolithDb _database;

        public IRepository<AppUser> AppUser { get; }
        public IRepository<Deal> Deal { get; }
        public IRepository<DealMilestone> DealMilestone { get; }
        public IRepository<DealUser> DealUser { get; }
        public IRepository<DealUserPermission> DealUserPermission { get; }
        public IRepository<Organization> Organization { get; }
        public IRepository<OrganizationMember> OrganizationMember { get; }
        public IRepository<OrganizationTeam> OrganizationTeam { get; }
        public IRepository<OrganizationTeamMember> OrganizationTeamMember { get; }
        public IRepository<OrganizationCompany> OrganizationCompany { get; }
        public IRepository<OrganizationCompanyMember> OrganizationCompanyMember { get; }
        public IRepository<OrganizationCompanyTeam> OrganizationCompanyTeam { get; }

        public RepositoryContext(MeracqMonolithDb database)
        {
            this._database = database;
            this.AppUser = new AppUserRepository(database);
            this.OrganizationCompanyMember = new OrganizationCompanyMemberRepository(database);
            this.OrganizationCompany = new OrganizationCompanyRepository(database);
            this.OrganizationCompanyTeam = new OrganizationCompanyTeamRepository(database);
            this.Deal = new DealRepository(database);
            this.DealMilestone = new DealMilestoneRepository(database);
            this.DealUser = new DealUserRepository(database);
            this.DealUserPermission = new DealUserPermissionRepository(database);
            this.Organization = new OrganizationRepository(database);
            this.OrganizationMember = new OrganizationMemberRepository(database);
            this.OrganizationTeam = new OrganizationTeamRepository(database);
            this.OrganizationTeamMember = new OrganizationTeamMemberRepository(database);
        }

        public Task<int> SaveChangesAsync()
        {
            return this._database.SaveChangesAsync();
        }

        public Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return this._database.Database.BeginTransactionAsync();
        }

        public EntityEntry<T> Entry<T>(T entity) where T : class
        {
            return this._database.Entry(entity);
        }
    }
}
