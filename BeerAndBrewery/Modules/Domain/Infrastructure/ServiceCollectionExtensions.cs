using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using BeerAndBrewery.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BeerAndBrewery.Modules.Domain.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDomainInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<DomainDbContext>((provider, options) =>
        {
            var sqlConnectionOptions = provider.GetService<IOptions<SqlConnectionOptions>>();
            options.UseSqlServer(sqlConnectionOptions?.Value.SqlConnection);
        });

        return services;
    }
}