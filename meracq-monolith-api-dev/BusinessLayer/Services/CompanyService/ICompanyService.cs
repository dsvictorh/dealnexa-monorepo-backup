using BusinessLayer.Commands;
using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface ICompanyService
    {
        Task<ServiceResponse<PaginatedResult<CompanyResult>>> ListPaginatedCompanies(ListPaginatedCompanies command);
        Task<ServiceResponse<CompanyResult>> InsertCompany(InsertCompany command);
        Task<ServiceResponse<CompanyResult>> UpdateCompany(UpdateCompany command);
        Task<ServiceResponse<CompanyResult>> DeleteCompany(DeleteCompany command);
    }
}
