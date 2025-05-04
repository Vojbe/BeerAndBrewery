using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Owner
{
    [Key]
    public int PersonId { get; set; }
    [StringLength(50)]
    public string Location { get; set; } = null!;
    [StringLength(50)]
    public string? Company { get; set; }
    public Person Person { get; set; } = null!;
}