using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.API.Address;

public class PutRequest : AddressIdRequest
{
    [MaxLength(50)]
    public string Street { get; set; } = null!;
    [MaxLength(50)]
    public string Number { get; set; } = null!;
    [MaxLength(50)]
    public string City { get; set; } = null!;
    public int PostalCode { get; set; }
}