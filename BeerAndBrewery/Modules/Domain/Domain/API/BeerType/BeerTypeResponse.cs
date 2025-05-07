using BeerAndBrewery.Modules.Domain.API.Hop;
using BeerAndBrewery.Modules.Domain.API.Package;

namespace BeerAndBrewery.Modules.Domain.API.BeerType;

public class BeerTypeResponse
{
    public int BeerTypeId { get; set; }
    public int BeerId { get; set; }
    public string Name { get; set; } = null!;
    public int Degree { get; set; }
    public ICollection<HopResponse> Hops { get; set; } = null!;
    public ICollection<PackageResponse> Packages { get; set; } = null!;

    public static BeerTypeResponse MapFromBeerType(Core.Entity.BeerType beerType)
    {
        return new BeerTypeResponse
        {
            BeerTypeId = beerType.BeerTypeId,
            BeerId = beerType.BeerId,
            Name = beerType.Name,
            Degree = beerType.Degree
        };
    }

    public static BeerTypeResponse MapAllFromBeerType(Core.Entity.BeerType beerType)
    {
        return new BeerTypeResponse
        {
            BeerTypeId = beerType.BeerTypeId,
            BeerId = beerType.BeerId,
            Name = beerType.Name,
            Degree = beerType.Degree,
            Hops = beerType.Hops.Select(HopResponse.MapFromHop).ToList(),
            Packages = beerType.Packages.Select(PackageResponse.MapFromPackage).ToList()
        };
    }
}