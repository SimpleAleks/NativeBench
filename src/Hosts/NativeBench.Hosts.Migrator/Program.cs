using Microsoft.EntityFrameworkCore;
using NativeBench.Hosts.Migrator;
using NativeBench.Hosts.Migrator.DbContexts;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres") ?? throw new ArgumentNullException();
builder.Services.AddDbContext<MigratorDbContext>(options => options.UseNpgsql(connectionString));

var host = builder.Build();

var serviceProvider = host.Services;
using var scope = serviceProvider.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<MigratorDbContext>();
await context.Database.MigrateAsync();