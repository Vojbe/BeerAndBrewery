using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public class PostRequest
{
    [MaxLength(50), Required]
    public string FirstName { get; set; } = null!;
    [MaxLength(50), Required]
    public string LastName { get; set; } = null!;
}