using BusinessLayer.Services;
using DataLayer;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer
{
    public static class BusinessLayerInjectionExtension
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
        {
            //SERVICES
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IOrganizationService, OrganizationService>();

            //DATA LAYER
            services.AddDataLayer();

            //MAPSTER MAPS
            TypeAdapterConfig.GlobalSettings.Scan(typeof(BusinessLayerInjectionExtension).Assembly);

            return services;
        }
    }
}
