using DataLayer.Entity;
using DataLayer.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DataLayer
{
    public static class DataLayerInjectionExtension
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services)
        {
            services.AddDbContext<DealPlatformMonolithDB>();
            services.AddScoped<IRepositoryContext, RepositoryContext>();
            return services;
        }
    }
}
