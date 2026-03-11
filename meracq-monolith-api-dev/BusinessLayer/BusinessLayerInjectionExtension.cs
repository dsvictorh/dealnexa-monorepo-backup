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
            services.AddScoped<IHealthService, HealthService>();
            services.AddScoped<IAppUserService, AppUserService>();
            services.AddScoped<IDealService, DealService>();
            services.AddScoped<IDealTaskService, DealTaskService>();
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IOrganizationTeamService, OrganizationTeamService>();
            services.AddScoped<IOrganizationTeamMemberService, OrganizationTeamMemberService>();
            services.AddScoped<IOrganizationMemberService, OrganizationMemberService>();
            services.AddScoped<IOrganizationCompanyService, OrganizationCompanyService>();
            services.AddScoped<IOrganizationCompanyMemberService, OrganizationCompanyMemberService>();
            services.AddScoped<IOrganizationCompanyTeamService, OrganizationCompanyTeamService>();

            //DATA LAYER
            services.AddDataLayer();

            //MAPSTER MAPS
            TypeAdapterConfig.GlobalSettings.Scan(typeof(BusinessLayerInjectionExtension).Assembly);

            return services;
        }
    }
}
