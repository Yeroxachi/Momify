using Microsoft.EntityFrameworkCore;
using Momify.Auth.Persistence.Entities;

namespace Momify.Auth.Persistence.Context;

public class MomifyAuthContext : DbContext
{
    public MomifyAuthContext(DbContextOptions options) : base(options)
    {
    }

    protected MomifyAuthContext() {}

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MomifyAuthContext).Assembly);
    }
}