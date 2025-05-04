using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace BeerAndBrewery.Modules.Identity.API;

public class AssignUserRoleEndpoint(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    : Endpoint<AssignUserRoleRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Put("users/{UserId}/roles/{RoleId}");
        Roles("Admin");
        Group<IdentityGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(AssignUserRoleRequest req, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(req.UserId);
        if (user is null)
        {
            return TypedResults.NotFound();
        }

        var role = await roleManager.FindByIdAsync(req.RoleId);
        if (role?.Name is null)
        {
            return TypedResults.NotFound();
        }

        await userManager.AddToRoleAsync(user, role.Name);
        return TypedResults.NoContent();
    }
}