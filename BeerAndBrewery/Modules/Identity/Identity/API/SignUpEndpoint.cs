using BeerAndBrewery.System.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BeerAndBrewery.Modules.Identity.API;

internal static class SignUpEndpoint
{
    public static async Task<Results<Ok, UnprocessableEntity<IEnumerable<ValidationIssue>>>> HandleAsync(
        [FromBody] SignUpRequest request,
        UserManager<IdentityUser> userManager)
    {
        var validationIssues = PropertiesValidator.Validate(request);
        if (validationIssues.Any())
        {
            return TypedResults.UnprocessableEntity(validationIssues);
        }

        var username = request.Username.Trim();
        var signUpUser = new IdentityUser(username)
        {
            Email = request.Email
        };

        // Password pre-validation
        foreach (var validator in userManager.PasswordValidators)
        {
            var validationResult = await validator.ValidateAsync(userManager, signUpUser, request.Password);
            if (!validationResult.Succeeded)
            {
                return TypedResults.UnprocessableEntity<IEnumerable<ValidationIssue>>(
                [
                    new ValidationIssue(nameof(request.Password), ValidationIssueType.InvalidValue)
                ]);
            }
        }

        var result = await userManager.CreateAsync(signUpUser);
        if (!result.Succeeded)
        {
            var primaryError = result.Errors.FirstOrDefault();

            if (primaryError?.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
            {
                return TypedResults.UnprocessableEntity<IEnumerable<ValidationIssue>>(
                [
                    new ValidationIssue(nameof(request.Username), ValidationIssueType.Duplicate)
                ]);
            }

            return TypedResults.UnprocessableEntity<IEnumerable<ValidationIssue>>([]);
        }

        var addPasswordResult = await userManager.AddPasswordAsync(signUpUser, request.Password);
        if (!addPasswordResult.Succeeded)
        {
            return TypedResults.UnprocessableEntity<IEnumerable<ValidationIssue>>(
            [
                new ValidationIssue(nameof(request.Password), ValidationIssueType.InvalidValue)
            ]);
        }

        return TypedResults.Ok();
    }
}
