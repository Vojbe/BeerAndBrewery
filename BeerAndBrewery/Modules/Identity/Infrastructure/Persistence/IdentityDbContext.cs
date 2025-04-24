using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Identity.Infrastructure.Persistence;

internal class IdentityDbContext(DbContextOptions<IdentityDbContext> options)
    : Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext(options);