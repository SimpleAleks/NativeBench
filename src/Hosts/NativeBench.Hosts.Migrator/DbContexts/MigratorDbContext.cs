using Microsoft.EntityFrameworkCore;
using NativeBench.Infrastructure.DataAccess.DbContexts;

namespace NativeBench.Hosts.Migrator.DbContexts;

public class MigratorDbContext : NativeBenchDbContext
{
    public MigratorDbContext(DbContextOptions options) : base(options)
    {
    }
}