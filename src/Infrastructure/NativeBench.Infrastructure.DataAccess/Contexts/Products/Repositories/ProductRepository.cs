using Dapper;
using NativeBench.Application.Contexts.Products.Repositories;
using NativeBench.Contracts.Contexts.Products;
using NativeBench.Infrastructure.DataAccess.Connections;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Products.Repositories;

/// <inheritdoc />
public sealed class ProductRepository : IProductRepository
{
    private readonly IDbConnectionFactory _connections;

    public ProductRepository(IDbConnectionFactory connections)
    {
        _connections = connections;
    }

    /// <inheritdoc />
    public async Task<ProductDto[]> GetByIdsAsync(ICollection<int> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        };

        // ВАЖНО: ниже используется PostgreSQL-специфика (ANY(@ids)).
        // Если у вас другой SQL-диалект, замените на "WHERE id IN @ids".
        const string sql = @"
            select
                id     as Id,
                name   as Name,
                description as Description,
                price  as Price
            from ""Product""
            where id = any(@ids);
        ";

        using var conn = _connections.Create();

        var cmd = new CommandDefinition(
            commandText: sql,
            parameters: new { ids = ids.ToArray() },
            cancellationToken: cancellationToken);

        var rows = await conn.QueryAsync<ProductDto>(cmd);
        return rows.AsList().ToArray();
    }
}