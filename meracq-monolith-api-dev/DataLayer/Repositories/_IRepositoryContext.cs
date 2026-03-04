using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace DataLayer.Repositories
{
    public interface IRepositoryContext
    {
        IRepository<AppUser> AppUser { get; }
        IRepository<Deal> Deal { get; }
        IRepository<DealMilestone> DealMilestone { get; }
        IRepository<DealUser> DealUser { get; }
        IRepository<DealUserPermission> DealUserPermission { get; }
        IRepository<Organization> Organization { get; }
        IRepository<OrganizationMember> OrganizationMember { get; }
        IRepository<OrganizationTeam> OrganizationTeam { get; }
        IRepository<OrganizationTeamMember> OrganizationTeamMember { get; }
        IRepository<OrganizationCompany> OrganizationCompany { get; }
        IRepository<OrganizationCompanyMember> OrganizationCompanyMember { get; }
        IRepository<OrganizationCompanyTeam> OrganizationCompanyTeam { get; }
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        EntityEntry<T> Entry<T>(T entity) where T : class;
    }
}
