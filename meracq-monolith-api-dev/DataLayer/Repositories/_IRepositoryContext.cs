using DataLayer.Database.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace DataLayer.Repositories
{
    public interface IRepositoryContext
    {
        IRepository<Company> Company { get; }
        IRepository<CompanyMember> CompanyMember { get; }
        IRepository<CompanyTeam> CompanyTeam { get; }
        IRepository<Deal> Deal { get; }
        IRepository<DealUser> DealUser { get; }
        IRepository<Organization> Organization { get; }
        IRepository<OrganizationMember> OrganizationMember { get; }
        IRepository<OrganizationTeamMember> OrganizationTeamMember { get; }
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
