using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public class PostRequest
{
    [MaxLength(50)]
    public string Name { get; set; } = null!;
    [MaxLength(50)]
    public string Consistency { get; set; } = null!;
    [MaxLength(50)]
    public string Origin { get; set; } = null!;
}