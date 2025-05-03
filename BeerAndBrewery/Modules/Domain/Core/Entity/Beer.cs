using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Beer
{
    public int BeerId { get; set; }
    public int BreweryId { get; set; }
    public int PersonId { get; set; }
    public int EmploymentId { get; set; }
    public int BrewerBreweryId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
}