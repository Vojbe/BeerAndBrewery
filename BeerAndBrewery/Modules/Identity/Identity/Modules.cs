using BeerAndBrewery.Modules.Identity.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BeerAndBrewery.Modules.Identity;

public static class Module
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityCore<IdentityUser>()
            .AddUserManager<UserManager<IdentityUser>>()
            .AddSignInManager<SignInManager>()
            .AddRoles<IdentityRole>()
            .AddIdentityDataContext()
            .AddDefaultTokenProviders();

        services.AddIdentityInfrastructure();

        services.Configure<IdentityOptions>(options =>
        {
            options.SignIn.RequireConfirmedEmail = false;
            options.Lockout.MaxFailedAccessAttempts = 6;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
        });

        var issuerSigningPlaintextKey = configuration["JWT:IssuerSigningKey"]
            ?? throw new InvalidOperationException();
        var issuer = configuration["JWT:Issuer"]
            ?? throw new InvalidOperationException();
        var audience = configuration["JWT:Audience"]
            ?? throw new InvalidOperationException();
        var accessTokenExpirationMinutes = configuration.GetValue<int?>("JWT:AccessTokenExpirationMinutes")
            ?? throw new InvalidOperationException();

        var issuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(issuerSigningPlaintextKey));
        services.AddSingleton(new JwtService(issuerSigningKey, issuer, audience, accessTokenExpirationMinutes));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = issuerSigningKey,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        return services;
    }
}