using Microsoft.EntityFrameworkCore;

namespace NativeBench.Infrastructure.DataAccess.DbContexts;

public class NativeBenchDbContext : DbContext
{
    public NativeBenchDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NativeBenchDbContext).Assembly);
    }
}