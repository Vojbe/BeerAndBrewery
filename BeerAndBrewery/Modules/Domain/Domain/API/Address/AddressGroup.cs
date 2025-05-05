using FastEndpoints;

namespace BeerAndBrewery.Modules.Domain.API.Address;

public sealed class AddressGroup : Group
{
    public AddressGroup()
    {
        Configure("address", ep =>
        {

        });
    }
}