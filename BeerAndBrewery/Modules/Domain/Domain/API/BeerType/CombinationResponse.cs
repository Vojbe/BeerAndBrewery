using BeerAndBrewery.Modules.Domain.API.Package;

namespace BeerAndBrewery.Modules.Domain.API.BeerType;

public class CombinationResponse
{
    public BeerTypeResponse beerTypeResponse { get; set; } = null!;
    public PackageResponse packageResponse { get; set; } = null!;
}