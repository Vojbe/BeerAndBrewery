using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Beer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int BeerId { get; set; }
    public int BreweryId { get; set; }
    public int PersonId { get; set; }
    public int EmploymentId { get; set; }
    public int BrewerBreweryId { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    public Brewery Brewery { get; set; } = null!;
    public HeadBrewer HeadBrewer { get; set; } = null!;
}