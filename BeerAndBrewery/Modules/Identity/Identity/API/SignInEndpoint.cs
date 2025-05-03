using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BeerAndBrewery.Modules.Identity.API;

internal static class SignInEndpoint
{
    public static async Task<Results<Ok<SignInResponse>, UnauthorizedHttpResult>> HandleAsync(
        [FromBody] SignInRequest request,
        UserManager<IdentityUser> userManager,
        SignInManager signInManager,
        JwtService jwtService)
    {
        var user = await userManager.FindByNameAsync(request.Username);
        if (user is null)
        {
            return TypedResults.Unauthorized();
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(user, request.Password, true);
        // Specific cases could be solved here: `signInResult.IsLockedOut`, `signInResult.IsNotAllowed`
        if (!signInResult.Succeeded)
        {
            return TypedResults.Unauthorized();
        }

        var userRoles = await userManager.GetRolesAsync(user);
        var accessToken = jwtService.GenerateAccessToken(userRoles);
        return TypedResults.Ok(new SignInResponse(accessToken));
    }
}
