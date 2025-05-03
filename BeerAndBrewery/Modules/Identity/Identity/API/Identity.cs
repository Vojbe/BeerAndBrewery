using FastEndpoints;

namespace BeerAndBrewery.Modules.Identity.API;

public sealed class Identity : Group
{
    public Identity()
    {
        Configure("identity", ep =>
        {

        });
    }
}