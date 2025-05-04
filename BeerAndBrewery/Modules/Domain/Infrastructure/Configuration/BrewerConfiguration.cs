using BeerAndBrewery.Modules.Domain.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Configuration;

public class BrewerConfiguration : IEntityTypeConfiguration<Brewer>
{
    public void Configure(EntityTypeBuilder<Brewer> builder)
    {
        builder.HasOne(b => b.Person)
            .WithOne()
            .HasForeignKey<Brewer>(b => b.PersonId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}