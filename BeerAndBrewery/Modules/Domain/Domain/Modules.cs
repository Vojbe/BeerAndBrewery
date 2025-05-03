using BeerAndBrewery.Modules.Domain.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace BeerAndBrewery.Modules.Domain;

public static class Modules
{
    public static IServiceCollection AddDomainModule(this IServiceCollection services)
    {
        return services.AddDomainInfrastructure();
    }
}