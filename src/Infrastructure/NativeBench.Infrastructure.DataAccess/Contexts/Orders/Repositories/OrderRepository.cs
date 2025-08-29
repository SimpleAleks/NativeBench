using Dapper;
using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Application.Contexts.Orders.Repositories;
using NativeBench.Application.Mappers;
using NativeBench.Contracts.Contexts.Orders;
using NativeBench.Domain.Contexts.Orders;
using NativeBench.Domain.Contexts.Products;
using NativeBench.Domain.Contexts.Users;
using NativeBench.Infrastructure.DataAccess.Connections;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Orders.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _connections;
    private readonly IMapper _mapper;

    public OrderRepository(
        IDbConnectionFactory connections,
        IMapper mapper
        )
    {
        _connections = connections;
        _mapper = mapper;
    }

    public async Task<OrderFullDto?> GetById(int id, CancellationToken cancellationToken)
    {
        const string sql = """
        select o."Id",
            o."Status",
            o."CreatedAt",
            o."TotalPrice",
        
            o."UserId",
            u."FullName",
            u."Email",
        
            p."Id",
            p."Name",
            p."Description",
            p."Price"
        from "Order" o
                 join "User" u on u."Id" = o."UserId"
                 left join "OrderItem" oi on oi."OrderId" = o."Id"
                 left join "Product" p on p."Id" = oi."ProductId"
        where o."Id" = @id
        """;

        using var conn = _connections.Create();

        var cmd = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);
        var rows = await conn.QueryAsync<Order, User, Product, Order>(cmd, (order, user, product) =>
        {
            order.User = user;
            order.Products ??= [];
            order.Products.Add(product);
            return order;
        }, "UserId, Id");

        var first = rows.FirstOrDefault();
        // Нет строк — нет заказа
        if (first is null)
            return null;

        /*
        // Собираем продукты, избегая дубликатов (если вдруг есть несколько позиций с одним ProductId)
        var seen = new HashSet<int>();
        foreach (var r in rows)
        {
            // Когда нет продуктов (заказ без позиций), p_id будет NULL
            if (r.p_id is null) continue;

            int pid = (int)r.p_id;
            if (!seen.Add(pid)) continue;

            dto.Products!.Add(new ProductDto
            {
                Id = pid,
                Name = (string?)r.p_name,
                Description = (string?)r.p_description,
                Price = (decimal)r.p_price
            });
        }*/

        return null;
    }

    public async Task<int> CreateAsync(OrderCreateModel createModel, CancellationToken cancellationToken) => 1;
    /*{
        // ожидаем, что createModel.Products: IDictionary<int, int> (productId -> quantity)
        var items = createModel.Products ?? new Dictionary<int, int>();
        if (items.Count == 0)
            throw new InvalidOperationException("Нельзя создать заказ без позиций.");

        using var conn = _connections.Create();
        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync(cancellationToken);

        using var tx = conn.BeginTransaction();

        try
        {
            // 1) Получаем цены и считаем TotalPrice
            const string priceSql = @"
select ""Id"" as id, ""Price"" as price
from ""Product""
where ""Id"" = any(@ids);"; // для не-PG: where "Id" in @ids

            var ids = items.Keys.ToArray();
            var priceCmd = new CommandDefinition(priceSql, new { ids }, transaction: tx,
                cancellationToken: cancellationToken);
            var prices =
                (await conn.QueryAsync<(int id, decimal price)>(priceCmd)).ToDictionary(x => x.id, x => x.price);

            // Проверим, что все продукты существуют
            var missing = ids.Where(i => !prices.ContainsKey(i)).ToArray();
            if (missing.Length > 0)
                throw new InvalidOperationException($"Некоторые продукты не найдены: {string.Join(", ", missing)}");

            decimal totalPrice = 0m;
            foreach (var (pid, qty) in items)
                totalPrice += prices[pid] * qty;

            // 2) Вставляем заказ (Status = Created, CreatedAt = now UTC)
            const string insertOrderSql = @"
insert into ""Order"" (""Status"", ""CreatedAt"", ""UserId"", ""TotalPrice"")
values (@status, @createdAtUtc, @userId, @totalPrice)
returning ""Id"";";

            var insertOrderCmd = new CommandDefinition(
                insertOrderSql,
                new
                {
                    status = (int)OrderStatus.Created,
                    createdAtUtc = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
                    userId = createModel.UserId,
                    totalPrice
                },
                transaction: tx,
                cancellationToken: cancellationToken);

            var orderId = await conn.ExecuteScalarAsync<int>(insertOrderCmd);

            // 3) Вставляем позиции
            const string insertItemSql = @"
insert into ""OrderItem"" (""OrderId"", ""ProductId"", ""Quantity"")
values (@orderId, @productId, @quantity);";

            // пакетно через Dapper (перебор по items)
            foreach (var (pid, qty) in items)
            {
                var insertItemCmd = new CommandDefinition(
                    insertItemSql,
                    new { orderId, productId = pid, quantity = qty },
                    transaction: tx,
                    cancellationToken: cancellationToken);

                await conn.ExecuteAsync(insertItemCmd);
            }

            tx.Commit();
            return orderId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }*/
}