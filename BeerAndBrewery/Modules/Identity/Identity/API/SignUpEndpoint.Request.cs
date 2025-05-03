using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Identity.API;

internal record SignUpRequest(
    [property: Required, StringLength(256)]
    string Username,

    [property: Required]
    string Password,

    [property: Required, EmailAddress]
    string Email
);
