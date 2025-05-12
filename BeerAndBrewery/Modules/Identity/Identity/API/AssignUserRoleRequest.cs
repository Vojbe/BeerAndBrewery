namespace BeerAndBrewery.Modules.Identity.API;

public class AssignUserRoleRequest
{
    public string UserId { get; set; } = null!;
    public string RoleId { get; set; } = null!;
}