using NativeBench.Application.Contexts.Orders.Repositories;
using NativeBench.Domain.Contexts.Orders;
using NativeBench.Infrastructure.Repositories;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Orders.Repositories;

/// <inheritdoc />
public class OrderItemRepository : IOrderItemRepository
{
    private readonly IRepository<OrderItem> _repository;

    /// <summary>
    /// Инициализирует экземпляр <see cref="OrderItemRepository"/>.
    /// </summary>
    public OrderItemRepository(IRepository<OrderItem> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public Task LinkOrderWithProducts(int orderId, IDictionary<int, int> products, CancellationToken cancellationToken)
    {
        var orderItems = products.Select(p => new OrderItem
        {
            OrderId = orderId,
            ProductId = p.Key,
            Quantity = p.Value,
        });

        return _repository.AddRangeAsync(orderItems, cancellationToken);
    }
}