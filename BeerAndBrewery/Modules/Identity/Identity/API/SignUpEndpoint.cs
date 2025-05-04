using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace BeerAndBrewery.Modules.Identity.API;

public class SignUpEndpoint(UserManager<IdentityUser> userManager) : Endpoint<SignUpRequest, Results<NoContent, BadRequest<string>>>
{
    public override void Configure()
    {
        Post("sign-up");
        AllowAnonymous();
        Group<IdentityGroup>();
    }

    public override async Task<Results<NoContent, BadRequest<string>>> ExecuteAsync(SignUpRequest req, CancellationToken ct)
    {
        var username = req.Username.Trim();
        var signUpUser = new IdentityUser(username)
        {
            Email = req.Email
        };

        foreach (var validator in userManager.PasswordValidators)
        {
            var validationResult = await validator.ValidateAsync(userManager, signUpUser, req.Password);
            if (!validationResult.Succeeded)
            {
                return TypedResults.BadRequest(nameof(req.Password) + " is invalid");
            }
        }

        var result = await userManager.CreateAsync(signUpUser);
        if (!result.Succeeded)
        {
            var primaryError = result.Errors.FirstOrDefault();

            if (primaryError?.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
            {
                return TypedResults.BadRequest(nameof(req.Username) + " is already taken");
            }

            return TypedResults.BadRequest("Something went wrong");
        }

        var addPasswordResult = await userManager.AddPasswordAsync(signUpUser, req.Password);
        if (!addPasswordResult.Succeeded)
        {
            return TypedResults.BadRequest(nameof(req.Password) + " is invalid");
        }

        return TypedResults.NoContent();
    }
}