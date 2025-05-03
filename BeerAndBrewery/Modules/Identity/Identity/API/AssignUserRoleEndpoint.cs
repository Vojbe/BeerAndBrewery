using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace BeerAndBrewery.Modules.Identity.API;

internal static class AssignUserRoleEndpoint
{
    public static async Task<Results<Ok, NotFound>> HandleAsync(
        string userId,
        string roleId,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return TypedResults.NotFound();
        }

        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null || role.Name is null)
        {
            return TypedResults.NotFound();
        }

        await userManager.AddToRoleAsync(user, role.Name);
        return TypedResults.Ok();
    }
}
