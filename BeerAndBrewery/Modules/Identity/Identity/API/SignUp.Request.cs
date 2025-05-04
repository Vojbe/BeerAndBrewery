using System.ComponentModel.DataAnnotations;

namespace BeerAndBrewery.Modules.Identity.API;

public class SignUpRequest
{
    [Required, StringLength(256)]
    public string Username { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;

    [Required, EmailAddress]
    public string Email { get; set; } = null!;
};