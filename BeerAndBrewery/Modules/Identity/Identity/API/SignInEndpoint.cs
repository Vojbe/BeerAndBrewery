using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace BeerAndBrewery.Modules.Identity.API;

public class SignInEndpoint(UserManager<IdentityUser> userManager, SignInManager signInManager, JwtService jwtService)
    : Endpoint<SignInRequest, Results<Ok<SignInResponse>, UnauthorizedHttpResult>>
{
    public override void Configure()
    {
        Post("sign-in");
        AllowAnonymous();
        Description(b => b.Produces(401));
        Group<IdentityGroup>();
    }

    public override async Task<Results<Ok<SignInResponse>, UnauthorizedHttpResult>> ExecuteAsync(SignInRequest req,
        CancellationToken ct)
    {
        var user = await userManager.FindByNameAsync(req.Username);
        if (user is null)
        {
            return TypedResults.Unauthorized();
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(user, req.Password, true);
        // Specific cases could be solved here: `signInResult.IsLockedOut`, `signInResult.IsNotAllowed`
        if (!signInResult.Succeeded)
        {
            return TypedResults.Unauthorized();
        }

        var userRoles = await userManager.GetRolesAsync(user);
        var accessToken = jwtService.GenerateAccessToken(userRoles);
        return TypedResults.Ok(new SignInResponse { AccessToken = accessToken });
    }
}