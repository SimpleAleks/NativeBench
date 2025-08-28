using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Application.Contexts.Orders.Repositories;

/// <summary>
/// Сервис для работы с заказами.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Получает заказ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Информация о заказе.</returns>
    Task<OrderFullDto?> GetById(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Создаёт заказ.
    /// </summary>
    /// <param name="createModel">Модель создания заказа.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Информация о созданном заказе.</returns>
    Task<int> CreateAsync(OrderCreateModel createModel, CancellationToken cancellationToken);
}