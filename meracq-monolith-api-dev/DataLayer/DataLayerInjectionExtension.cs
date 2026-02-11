using DataLayer.Database;
using DataLayer.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DataLayer
{
    public static class DataLayerInjectionExtension
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services)
        {
            services.AddDbContext<MeracqMonolithDb>();
            services.AddScoped<IRepositoryContext, RepositoryContext>();
            return services;
        }
    }
}
