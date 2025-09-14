using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Momify.Cities.Persistence.Entities;

namespace Momify.Cities.Persistence.EntityConfiguration;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}