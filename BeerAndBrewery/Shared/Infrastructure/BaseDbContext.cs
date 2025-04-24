using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Shared.Infrastructure;

public abstract class BaseDbContext(DbContextOptions options) : DbContext(options);