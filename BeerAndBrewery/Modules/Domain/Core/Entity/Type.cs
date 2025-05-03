using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Type
{
    public int TypeId { get; set; }
    public int BeerId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    public int Degree { get; set; }
}