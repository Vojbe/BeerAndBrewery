using BeerAndBrewery.Modules.Domain.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Configuration;

public class BeerConfiguration : IEntityTypeConfiguration<Beer>
{
    public void Configure(EntityTypeBuilder<Beer> builder)
    {
        builder.HasOne(b => b.Brewery)
            .WithMany()
            .HasForeignKey(b => b.BreweryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.HeadBrewer)
            .WithMany()
            .HasForeignKey(b => new { b.EmploymentId, b.BrewerBreweryId, b.PersonId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.ToTable(b => b.HasCheckConstraint("chk_brewery_head_brewer", "Beer.BreweryId = Beer.BrewerBreweryId"));
    }
}