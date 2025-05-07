using BeerAndBrewery.Modules.Domain.API.Address;
using BeerAndBrewery.Modules.Domain.API.Owner;

namespace BeerAndBrewery.Modules.Domain.API.Brewery;

public class BreweryResponse
{
    public int BreweryId { get; set; }
    public int PersonId { get; set; }
    public int AddressId { get; set; }
    public string Name { get; set; } = null!;
    public string Contact { get; set; } = null!;
    public AddressResponse Address { get; set; } = null!;
    public OwnerResponse Owner { get; set; } = null!;

    public static BreweryResponse MapFromBrewery(Core.Entity.Brewery brewery)
    {
        return new BreweryResponse
        {
            BreweryId = brewery.BreweryId,
            PersonId = brewery.PersonId,
            AddressId = brewery.AddressId,
            Name = brewery.Name,
            Contact = brewery.Contact,
            Address = AddressResponse.MapFromAddress(brewery.Address),
            Owner = OwnerResponse.MapFromOwner(brewery.Owner)
        };
    }
}