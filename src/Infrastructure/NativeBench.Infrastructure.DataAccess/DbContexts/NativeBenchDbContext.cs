using Dapper;
using Microsoft.EntityFrameworkCore;
using NativeBench.Domain.Contexts.Orders;
using NativeBench.Domain.Contexts.Products;
using NativeBench.Domain.Contexts.Users;

namespace NativeBench.Infrastructure.DataAccess.DbContexts;

public class NativeBenchDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    public NativeBenchDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NativeBenchDbContext).Assembly);
    }
}