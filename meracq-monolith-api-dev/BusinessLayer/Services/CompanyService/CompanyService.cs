using BusinessLayer.Commands;
using DataLayer.Repositories;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    internal class CompanyService : ICompanyService
    {
        private readonly IRepositoryContext _context;

        public CompanyService(IRepositoryContext context)
        {
            this._context = context;
        }
    }
}
