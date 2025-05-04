using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Hop
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int HopId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    [StringLength(50)]
    public string Consistency { get; set; } = null!;
    [StringLength(50)]
    public string Origin { get; set; } = null!;
    public ICollection<BeerType> BeerTypes { get; set; } = null!;
}