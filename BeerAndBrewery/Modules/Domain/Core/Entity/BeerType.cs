using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class BeerType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int BeerTypeId { get; set; }
    public int BeerId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    public int Degree { get; set; }
    public Beer Beer { get; set; } = null!;
    public ICollection<Hop> Hops { get; set; } = null!;
    public ICollection<Package> Packages { get; set; } = null!;
}