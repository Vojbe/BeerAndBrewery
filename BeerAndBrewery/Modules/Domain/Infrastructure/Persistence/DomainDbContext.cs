using System.Reflection;
using BeerAndBrewery.Shared.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;

public class DomainDbContext(DbContextOptions<DomainDbContext> options) : BaseDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}