using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Package
{
    public int PackageId { get; set; }
    [StringLength(50)]
    public string Material { get; set; } = null!;
    public int Capacity { get; set; }
}