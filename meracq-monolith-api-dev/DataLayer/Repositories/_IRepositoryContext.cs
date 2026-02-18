using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace DataLayer.Repositories
{
    public interface IRepositoryContext
    {
        IRepository<AppUser> AppUser { get; }
        IRepository<CompanyMember> CompanyMember { get; }
        IRepository<Company> Company { get; }
        IRepository<CompanyTeam> CompanyTeam { get; }
        IRepository<Deal> Deal { get; }
        IRepository<DealUser> DealUser { get; }
        IRepository<Organization> Organization { get; }
        IRepository<OrganizationMember> OrganizationMember { get; }
        IRepository<OrganizationTeam> OrganizationTeam { get; }
        IRepository<OrganizationTeamMember> OrganizationTeamMember { get; }
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        EntityEntry<T> Entry<T>(T entity) where T : class;
    }
}
