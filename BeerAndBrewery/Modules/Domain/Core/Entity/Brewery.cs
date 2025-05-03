using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Brewery
{
    public int BreweryId { get; set; }
    public int PersonId { get; set; }
    public int AddressId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    [StringLength(25)]
    public string Contact { get; set; } = null!;
}