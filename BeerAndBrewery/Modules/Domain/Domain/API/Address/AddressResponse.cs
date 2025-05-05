namespace BeerAndBrewery.Modules.Domain.API.Address;

public class AddressResponse
{
    public int AddressId { get; set; }
    public string Street { get; set; } = null!;
    public string Number { get; set; } = null!;
    public string City { get; set; } = null!;
    public int PostalCode { get; set; }

    public static AddressResponse MapFromAddress(Core.Entity.Address address)
    {
        return new AddressResponse
        {
            AddressId = address.AddressId,
            Street = address.Street,
            Number = address.Number, 
            City = address.City,
            PostalCode = address.PostalCode
        };
    }
}