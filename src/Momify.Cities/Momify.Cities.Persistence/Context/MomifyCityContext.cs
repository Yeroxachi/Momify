using Microsoft.EntityFrameworkCore;
using Momify.Cities.Persistence.Entities;

namespace Momify.Cities.Persistence.Context;

public class MomifyCityContext : DbContext
{
    public MomifyCityContext(DbContextOptions options) : base(options)
    {
    }

    protected MomifyCityContext() {}

    public DbSet<City> Cities { get; set; } = default!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MomifyCityContext).Assembly);
    }
}