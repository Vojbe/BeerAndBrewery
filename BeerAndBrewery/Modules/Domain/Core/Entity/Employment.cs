namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Employment
{
    public int EmploymentId { get; set; }
    public int PersonId { get; set; }
    public int BreweryId { get; set; }
    public DateTime BeginDate { get; set; }
    public DateTime EndDate { get; set; }
}