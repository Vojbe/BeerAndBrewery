using FastEndpoints;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public sealed class HopGroup : Group
{
    public HopGroup()
    {
        Configure("hop", ep =>
        {

        });
    }
}