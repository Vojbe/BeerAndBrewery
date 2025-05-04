using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Brewery
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int BreweryId { get; set; }
    public int PersonId { get; set; }
    public int AddressId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    [StringLength(25)]
    public string Contact { get; set; } = null!;
    public Address Address { get; set; } = null!;
    public Owner Owner { get; set; } = null!;
    public ICollection<Employment> Employments { get; set; } = null!;
}