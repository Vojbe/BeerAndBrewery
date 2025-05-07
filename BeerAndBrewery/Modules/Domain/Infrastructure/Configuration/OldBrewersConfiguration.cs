using BeerAndBrewery.Modules.Domain.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Configuration;

public class OldBrewersConfiguration : IEntityTypeConfiguration<OldBrewers>
{
    public void Configure(EntityTypeBuilder<OldBrewers> builder)
    {
        builder.HasNoKey().ToView("OldBrewers");
    }
}