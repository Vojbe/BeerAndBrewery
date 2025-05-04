using BeerAndBrewery.Modules.Domain.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Configuration;

public class BeerTypeConfiguration : IEntityTypeConfiguration<BeerType>
{
    public void Configure(EntityTypeBuilder<BeerType> builder)
    {
        builder.HasOne(b => b.Beer)
            .WithMany()
            .HasForeignKey(b => b.BeerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(b => b.Hops)
            .WithMany(h => h.BeerTypes)
            .UsingEntity(
                "HopType",
                l => l.HasOne(typeof(Hop)).WithMany().HasForeignKey("HopId").HasPrincipalKey(nameof(Hop.HopId)),
                r => r.HasOne(typeof(BeerType)).WithMany().HasForeignKey("BeerTypeId").HasPrincipalKey(nameof(BeerType.BeerTypeId)),
                j => j.HasKey("HopId", "BeerTypeId"));

        builder.HasMany(b => b.Packages)
            .WithMany(p => p.BeerTypes)
            .UsingEntity(
                "PackageType",
                l => l.HasOne(typeof(Package)).WithMany().HasForeignKey("PackageId").HasPrincipalKey(nameof(Package.PackageId)),
                r => r.HasOne(typeof(BeerType)).WithMany().HasForeignKey("BeerTypeId").HasPrincipalKey(nameof(BeerType.BeerTypeId)),
                j => j.HasKey("PackageId", "BeerTypeId"));
    }
}