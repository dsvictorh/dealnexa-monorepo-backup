using Meracq.Net.Sdk.Auth;
using Meracq.Net.Sdk.Auth.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Meracq.Net.Sdk.Auth.Extensions
{
    /// <summary>
    /// Provides dependency injection extensions for registering
    /// organization authorization services.
    /// </summary>
    public static class AuthLayerInjectionExtension
    {
        /// <summary>
        /// Registers organization authorization services and database context
        /// required for access checks and user authorization.
        /// </summary>
        /// <param name="services">Service collection to add services to.</param>
        /// <param name="connection">Database connection string.</param>
        /// <returns>Updated service collection.</returns>
        public static IServiceCollection AddOrganizationAuthorization(this IServiceCollection services, string connection)
        {
            services.AddDbContext<MeracqOrganizationAuthDb>(options =>
                options.UseNpgsql(connection));
            services.AddScoped<IAccessChecks, AccessChecks>();
            services.AddScoped<IUserAuthorization, UserAuthorization>();

            return services;
        }
    }
}
