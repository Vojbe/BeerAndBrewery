using BeerAndBrewery.Modules.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace BeerAndBrewery.Modules.Identity.Infrastructure;

public static class IdentityBuilderExtensions
{
    public static IdentityBuilder AddIdentityDataContext(this IdentityBuilder identityBuilder)
    {
        return identityBuilder.AddEntityFrameworkStores<IdentityDbContext>();
    }
}
