using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Address
{
    public int AddressId { get; set; }
    [StringLength(50)]
    public string Street { get; set; } = null!;
    [StringLength(15)]
    public string Number { get; set; } = null!;
    [StringLength(50)]
    public string City { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
}