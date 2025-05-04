using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Package
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PackageId { get; set; }
    [StringLength(50)]
    public string Material { get; set; } = null!;
    public int Capacity { get; set; }
    public ICollection<BeerType> BeerTypes { get; set; } = null!;
}