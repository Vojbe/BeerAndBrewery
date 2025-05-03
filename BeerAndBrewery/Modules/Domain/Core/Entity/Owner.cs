using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Owner
{
    public int PersonId { get; set; }
    [StringLength(50)]
    public string Location { get; set; } = null!;
    [StringLength(50)]
    public string Company { get; set; } = null!;
}