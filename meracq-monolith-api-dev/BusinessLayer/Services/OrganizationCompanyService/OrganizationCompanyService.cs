using BusinessLayer.Commands;
using BusinessLayer.Enums;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    internal class OrganizationCompanyService : IOrganizationCompanyService
    {
        private readonly IRepositoryContext _context;

        public OrganizationCompanyService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<PaginatedResult<OrganizationCompanyResult>> ListPaginatedOrganizationCompanies(ListAuthorizedPaginatedCommand command)
        {
            var search = command.Search?.ToLower();

            var (items, page) = await this._context.OrganizationCompany.Query
                    .Where(oc => oc.OrganizationId == command.Claims.OrganizationId
                        && !oc.IsDeleted
                        && (string.IsNullOrEmpty(search)
                            || (oc.Name.ToLower().Contains(search)))
                    )
                    .OrderBy(c => c.Name)
                    .AsNoTracking()
                    .ToPaginatedResultAsync(command.Page, command.Size);

            var result = new PaginatedResult<OrganizationCompanyResult>
            {
                Items = items.Select(om => om.Adapt<OrganizationCompanyResult>()).ToList(),
                Page = page
            };

            return result;
        }

        public async Task<OrganizationCompanyResult?> GetOrganizationCompany(GetOrganizationCompany command)
        {
            var organizationCompany = await this._context.OrganizationCompany.Query
               .FirstOrDefaultAsync(oc => oc.Id == command.OrganizationCompanyId
                    && oc.OrganizationId == command.Claims.OrganizationId);

            if (organizationCompany == null)
            {
                return null;
            }

            var result = organizationCompany.Adapt<OrganizationCompanyResult>();
            return result;
        }

        public async Task<OrganizationCompanyResult> InsertOrganizationCompany(InsertOrganizationCompany command)
        {
            var organizationCompany = command.Adapt<OrganizationCompany>();

            this._context.OrganizationCompany.Insert(organizationCompany);
            await this._context.SaveChangesAsync();

            var result = organizationCompany.Adapt<OrganizationCompanyResult>();
            return result;
        }

        public async Task<OrganizationCompanyResult?> UpdateOrganizationCompany(UpdateOrganizationCompany command)
        {
            var organizationCompany = await this._context.OrganizationCompany.Query
                .FirstOrDefaultAsync(oc => oc.Id == command.OrganizationCompanyId
                    && oc.OrganizationId == command.Claims.OrganizationId);

            if (organizationCompany == null)
            {
                return null;
            }

            command.Adapt(organizationCompany);
            this._context.OrganizationCompany.Update(organizationCompany);
            await this._context.SaveChangesAsync();

            var result = organizationCompany.Adapt<OrganizationCompanyResult>();
            return result;
        }

        public async Task<OrganizationCompanyResult?> DeleteOrganizationCompany(DeleteOrganizationCompany command)
        {
            var organizationCompany = await this._context.OrganizationCompany.Query
                .FirstOrDefaultAsync(oc => oc.Id == command.OrganizationCompanyId
                    && oc.OrganizationId == command.Claims.OrganizationId);

            await using var transaction = await _context.BeginTransactionAsync();

            if (organizationCompany == null)
            {
                return null;
            }

            organizationCompany.IsDeleted = true;
            this._context.OrganizationCompany.Update(organizationCompany);
            await this._context.SaveChangesAsync();

            await this._context.Deal.Query
                .Where(d => d.OrganizationCompanyId == command.Claims.OrganizationCompanyId)
                .ExecuteUpdateAsync(usb => usb.SetProperty(d => d.DealStatusId, (int)DealStatuses.Archived));

            await this._context.DealUserPermission.Query
                .Where(dup => dup.DealUser.Deal.OrganizationCompanyId == command.Claims.OrganizationCompanyId)
                .ExecuteDeleteAsync();

            await this._context.DealUser.Query
                .Where(du => du.Deal.OrganizationCompanyId == command.Claims.OrganizationCompanyId)
                .ExecuteDeleteAsync();


            await transaction.CommitAsync();

            var result = organizationCompany.Adapt<OrganizationCompanyResult>();
            return result;
        }
    }
}
