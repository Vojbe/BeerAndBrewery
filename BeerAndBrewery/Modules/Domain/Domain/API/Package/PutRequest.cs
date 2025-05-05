using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public class PutRequest : PackageIdRequest
{
    [MaxLength(50)]
    public string Material { get; set; } = null!;
    public int Capacity { get; set; }
}