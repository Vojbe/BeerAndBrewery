using BeerAndBrewery.Modules.Domain.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Configuration;

public class OwnerConfiguration : IEntityTypeConfiguration<Owner>
{
    public void Configure(EntityTypeBuilder<Owner> builder)
    {
        builder.HasOne(o => o.Person)
            .WithOne()
            .HasForeignKey<Owner>(p => p.PersonId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}