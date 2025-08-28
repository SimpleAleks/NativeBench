namespace NativeBench.Application.Contexts.Orders.Repositories;

/// <summary>
/// Репозиторий для работы с позициями заказов.
/// </summary>
public interface IOrderItemRepository
{
    /// <summary>
    /// Связывает заказ с продуктами.
    /// </summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <param name="products">Идентификаторы продуктов.</param>
    /// <param name="cancellationToken"></param>
    Task LinkOrderWithProducts(int orderId, IDictionary<int, int> products, CancellationToken cancellationToken);
}