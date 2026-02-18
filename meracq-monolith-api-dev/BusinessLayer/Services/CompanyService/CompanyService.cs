using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Extensions;
using BusinessLayer.Results;
using BusinessLayer.Utils;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BusinessLayer.Services
{
    internal class CompanyService : ICompanyService
    {
        private readonly IRepositoryContext _context;

        public CompanyService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<ServiceResponse<PaginatedResult<CompanyResult>>> ListPaginatedCompanies(ListPaginatedCompanies command)
        {
            var response = new ServiceResponse<PaginatedResult<CompanyResult>>();
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.Company.Query
                    .Where(c => c.OrganizationId == command.OrganizationId
                        && !c.IsDeleted
                        && (string.IsNullOrEmpty(search)
                        || (c.Name.ToLower().Contains(search)
                            || c.Url.ToLower().Contains(search))))
                    .OrderBy(c => c.Name)
                    .AsNoTracking()
                    .ToPaginatedResultAsync(command.Page, command.Size);

            response.Value = new PaginatedResult<CompanyResult>
            {
                Items = items.Select(om => om.Adapt<CompanyResult>()).ToList(),
                Page = page
            };
            return response;
        }

        public async Task<ServiceResponse<CompanyResult>> InsertCompany(InsertCompany command)
        {
            var response = new ServiceResponse<CompanyResult>();

            if (!await this._context.Organization.Query.AnyAsync(o => o.Id == command.OrganizationId && !o.IsDeleted))
            {
                var (organizationKey, organizationLabel) = ValidationField.Set(nameof(command.OrganizationId), "Id");
                response.Messages[organizationKey] = [$"{nameof(Organization)} does not exist in the system"];
                response.Success = false;
                return response;
            }

            var companyUrlExists = await this._context.Company.Query.AnyAsync(c => c.Url == command.Url && c.OrganizationId == command.OrganizationId);
            if (companyUrlExists)
            {
                var (urlKey, urlLabel) = ValidationField.Set(nameof(command.Url));
                response.Messages[urlKey] = [$"{nameof(Company)} with {urlLabel.ToLower()} {command.Url} already exists in this organization"];
                response.Success = false;
                return response;
            }

            var company = command.Adapt<Company>();

            this._context.Company.Insert(company);
            await this._context.SaveChangesAsync();

            response.Value = company.Adapt<CompanyResult>();
            return response;
        }

        public async Task<ServiceResponse<CompanyResult>> UpdateCompany(UpdateCompany command)
        {
            var response = new ServiceResponse<CompanyResult>();

            var company = await this._context.Company.Query
                .FirstOrDefaultAsync(c => c.Id == command.CompanyId && !c.IsDeleted);

            if (company == null)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [$"{nameof(Company)} does not exist in the system"]);
                return response;
            }

            var companyUrlExists = await this._context.Company.Query.AnyAsync(c => c.Url == command.Url && c.OrganizationId == command.OrganizationId && c.Id != command.CompanyId);
            if (companyUrlExists)
            {
                var (urlKey, urlLabel) = ValidationField.Set(nameof(command.Url));
                response.Messages[urlKey] = [$"{nameof(Company)} with {urlLabel.ToLower()} {command.Url} already exists in this organization"];
                response.Success = false;
                return response;
            }

            command.Adapt(company);
            this._context.Company.Update(company);
            await this._context.SaveChangesAsync();

            response.Value = company.Adapt<CompanyResult>();
            return response;
        }

        public async Task<ServiceResponse<CompanyResult>> DeleteCompany(DeleteCompany command)
        {
            var response = new ServiceResponse<CompanyResult>();

            var company = await this._context.Company.Query
                .FirstOrDefaultAsync(c => c.Id == command.CompanyId && !c.IsDeleted);

            if (company == null)
            {
                response.StatusCode = HttpStatusCode.NotFound;
                response.Success = false;
                response.Messages.Add(Messages.GLOBAL_ERROR_KEY, [$"{nameof(Company)} does not exist in the system"]);
                return response;
            }

            company.IsDeleted = true;
            this._context.Company.Update(company);
            await this._context.SaveChangesAsync();

            response.Value = company.Adapt<CompanyResult>();
            return response;
        }
    }
}
