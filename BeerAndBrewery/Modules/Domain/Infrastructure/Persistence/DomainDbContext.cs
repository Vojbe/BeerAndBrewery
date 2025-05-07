using System.Reflection;
using BeerAndBrewery.Modules.Domain.Core.Entity;
using BeerAndBrewery.Shared.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;

public class DomainDbContext(DbContextOptions<DomainDbContext> options) : BaseDbContext(options)
{
    public DbSet<Address> Address { get; set; } = null!;
    public DbSet<Beer> Beer { get; set; } = null!;
    public DbSet<BeerType> BeerType { get; set; } = null!;
    public DbSet<Brewer> Brewer { get; set; } = null!;
    public DbSet<Brewery> Brewery { get; set; } = null!;
    public DbSet<Employment> Employment { get; set; } = null!;
    public DbSet<HeadBrewer> HeadBrewer { get; set; } = null!;
    public DbSet<Hop> Hop { get; set; } = null!;
    public DbSet<Owner> Owner { get; set; } = null!;
    public DbSet<Package> Package { get; set; } = null!;
    public DbSet<Person> Person { get; set; } = null!;
    public DbSet<OldBrewers> OldBrewers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}