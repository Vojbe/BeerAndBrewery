using FastEndpoints;

namespace BeerAndBrewery.Modules.Domain.API.BeerType;

public sealed class BeerTypeGroup : Group
{
    public BeerTypeGroup()
    {
        Configure("beer_type", ep =>
        {

        });
    }
}