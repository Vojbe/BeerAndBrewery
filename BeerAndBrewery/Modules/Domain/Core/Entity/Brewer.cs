using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Brewer
{
    [Key]
    public int PersonId { get; set; }
    public int Experience { get; set; }
    public int Age { get; set; }
    public Person Person { get; set; } = null!;
}