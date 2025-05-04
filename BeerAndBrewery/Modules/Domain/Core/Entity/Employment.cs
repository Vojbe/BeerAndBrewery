using System.ComponentModel.DataAnnotations.Schema;

namespace BeerAndBrewery.Modules.Domain.Core.Entity;

public class Employment
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int EmploymentId { get; set; }
    public int PersonId { get; set; }
    public int BreweryId { get; set; }
    public DateTime BeginDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Brewer Brewer { get; set; } = null!;
}