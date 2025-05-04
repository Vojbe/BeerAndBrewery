namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class HeadBrewer
{
    public int EmploymentId { get; set; }
    public int BreweryId { get; set; }
    public int PersonId { get; set; }
    public Employment Employment { get; set; } = null!;
}