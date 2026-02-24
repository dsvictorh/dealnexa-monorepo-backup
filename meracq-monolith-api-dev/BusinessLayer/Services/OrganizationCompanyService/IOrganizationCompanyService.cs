using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IOrganizationCompanyService
    {
        Task<PaginatedResult<OrganizationCompanyResult>> ListPaginatedOrganizationCompanies(ListPaginatedOrganizationCompanies command);
        Task<OrganizationCompanyResult?> GetOrganizationCompany(GetOrganizationCompany command);
        Task<OrganizationCompanyResult> InsertOrganizationCompany(InsertOrganizationCompany command);
        Task<OrganizationCompanyResult?> UpdateOrganizationCompany(UpdateOrganizationCompany command);
        Task<OrganizationCompanyResult?> DeleteOrganizationCompany(DeleteOrganizationCompany command);
    }
}
