using BeerAndBrewery.Modules.Domain.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Configuration;

public class HeadBrewerConfiguration : IEntityTypeConfiguration<HeadBrewer>
{
    public void Configure(EntityTypeBuilder<HeadBrewer> builder)
    {
        builder.HasKey(hb => new { hb.EmploymentId, hb.BreweryId, hb.PersonId });

        builder.HasIndex(hb => new { hb.EmploymentId, hb.BreweryId, hb.PersonId }).IsUnique();

        builder.HasOne(hb => hb.Employment)
            .WithOne()
            .HasForeignKey<HeadBrewer>(hb => new { hb.EmploymentId, hb.BreweryId, hb.PersonId })
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}