using BusinessLayer.Results;
using DataLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Reflection;

namespace BusinessLayer.Services
{
    internal class HealthService : IHealthService
    {
        private readonly IRepositoryContext _context;

        public HealthService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<HealthResult> CheckHealthAsync()
        {
            var result = new HealthResult
            {
                Version = Assembly.GetEntryAssembly()
                    ?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                    ?.InformationalVersion,
                Runtime = Environment.Version.ToString()
            };
            var sw = Stopwatch.StartNew();

            try
            {
                await this._context.Organization.Query.AnyAsync();
                sw.Stop();

                result.Checks["database"] = new HealthCheckItemResult
                {
                    Status = "pass",
                    ResponseTimeMs = (int)sw.ElapsedMilliseconds
                };
            }
            catch
            {
                sw.Stop();

                result.Status = "fail";
                result.Checks["database"] = new HealthCheckItemResult { Status = "fail" };
            }

            return result;
        }
    }
}
