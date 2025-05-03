using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Hop
{
    public int HopId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    [StringLength(50)]
    public string Consistency { get; set; } = null!;
    [StringLength(50)]
    public string Origin { get; set; } = null!;
}