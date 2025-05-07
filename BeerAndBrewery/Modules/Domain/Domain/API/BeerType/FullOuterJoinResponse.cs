namespace BeerAndBrewery.Modules.Domain.API.BeerType;

public class FullOuterJoinResponse
{
    public int? BeerTypeId { get; set; }
    public string? BeerTypeName { get; set; }
    public int? Degree { get; set; }
    public int? HopId { get; set; }
    public string? HopName { get; set; }
    public string? Consistency { get; set; }
    public string? Origin {get; set;}
}