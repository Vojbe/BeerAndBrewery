using BeerAndBrewery.Modules.Identity.Infrastructure.Persistence;
using BeerAndBrewery.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BeerAndBrewery.Modules.Identity.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<IdentityDbContext>((provider, options) =>
        {
            // TODO: React to missing configuration
            var sqlConnectionOptions = provider.GetService<IOptions<SqlConnectionOptions>>();
            options.UseSqlServer(sqlConnectionOptions?.Value.SqlConnection);
        });

        return services;
    }
}