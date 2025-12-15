using BusinessLayer.Services;
using DataLayer;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer
{
    public static class BusinessLayerInjectionExtension
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
        {
            //SERVICES
            services.AddScoped<IUserService, UserService>();

            //DATA LAYER
            services.AddDataLayer();
            return services;
        }
    }
}
