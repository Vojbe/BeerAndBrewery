using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Person
{
    public int PersonId { get; set; }
    [StringLength(50)]
    public string FirstName { get; set; } = null!;
    [StringLength(50)]
    public string LastName { get; set; } = null!;
}