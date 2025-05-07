using FastEndpoints;

namespace BeerAndBrewery.Modules.Domain.API.Brewery;

public sealed class BreweryGroup : Group
{
    public BreweryGroup()
    {
        Configure("brewery", ep =>
        {

        });
    }
}