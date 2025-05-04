using FastEndpoints;

namespace BeerAndBrewery.Modules.Identity.API;

public sealed class IdentityGroup : Group
{
    public IdentityGroup()
    {
        Configure("identity", ep =>
        {

        });
    }
}