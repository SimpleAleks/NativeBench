using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace NativeBench.Infrastructure.DataAccess.Connections;

public interface IDbConnectionFactory
{
    IDbConnection Create();
}

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Postgres") ?? throw new ArgumentNullException(nameof(_connectionString));
    }

    public IDbConnection Create()
    {
        return new NpgsqlConnection(_connectionString);
    }
}