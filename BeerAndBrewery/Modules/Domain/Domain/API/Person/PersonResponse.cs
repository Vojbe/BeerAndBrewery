namespace BeerAndBrewery.Modules.Domain.API.Person;

public class PersonResponse
{
    public int PersonId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public static PersonResponse MapFromPerson(Core.Entity.Person person)
    {
        return new PersonResponse
        {
            PersonId = person.PersonId,
            FirstName = person.FirstName,
            LastName = person.LastName
        };
    }
}