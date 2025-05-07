using BeerAndBrewery.Modules.Domain.API.Person;

namespace BeerAndBrewery.Modules.Domain.API.Owner;

public class OwnerResponse
{
    public int PersonId { get; set; }
    public string Location { get; set; } = null!;
    public string? Company { get; set; }
    public PersonResponse Person { get; set; } = null!;

    public static OwnerResponse MapFromOwner(Core.Entity.Owner owner)
    {
        return new OwnerResponse
        {
            PersonId = owner.PersonId,
            Location = owner.Location,
            Company = owner.Company,
            Person = PersonResponse.MapFromPerson(owner.Person)
        };
    }
}