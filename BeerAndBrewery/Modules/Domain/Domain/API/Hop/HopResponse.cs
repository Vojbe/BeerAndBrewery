using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public class HopResponse
{
    public int HopId { get; set; }
    public string Name { get; set; } = null!;
    public string Consistency { get; set; } = null!;
    public string Origin { get; set; } = null!;

    public static HopResponse MapFromHop(Core.Entity.Hop hop)
    {
        return new HopResponse
        {
            HopId = hop.HopId,
            Name = hop.Name,
            Consistency = hop.Consistency,
            Origin = hop.Origin
        };
    }
}