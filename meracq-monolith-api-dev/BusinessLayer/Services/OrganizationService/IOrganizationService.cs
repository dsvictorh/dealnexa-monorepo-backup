using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationService
    {
        Task<bool> OrganizationExists(Expression<Func<Organization, bool>> query);
        Task<List<UserOrganizationResult>> ListUserOrganizations(ListUserOrganizations command);
        Task<OrganizationResult> InsertOrganization(InsertOrganization command);
        Task<OrganizationResult?> UpdateOrganization(UpdateOrganization command);
    }
}
