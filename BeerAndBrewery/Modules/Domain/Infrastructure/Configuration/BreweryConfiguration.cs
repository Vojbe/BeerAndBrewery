using BeerAndBrewery.Modules.Domain.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Configuration;

public class BreweryConfiguration : IEntityTypeConfiguration<Brewery>
{
    public void Configure(EntityTypeBuilder<Brewery> builder)
    {
        builder.HasOne(b => b.Address)
            .WithMany()
            .HasForeignKey(b => b.AddressId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Owner)
            .WithMany()
            .HasForeignKey(b => b.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(b => b.Employments)
            .WithOne()
            .HasForeignKey(e => e.BreweryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}