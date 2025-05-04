using FastEndpoints;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public sealed class PersonGroup : Group
{
    public PersonGroup()
    {
        Configure("person", ep =>
        {

        });
    }
}