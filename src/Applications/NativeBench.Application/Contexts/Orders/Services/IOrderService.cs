using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Application.Contexts.Orders.Services;

/// <summary>
/// Сервис для работы с заказами.
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Создаёт заказ.
    /// </summary>
    /// <param name="dto">Модель данных для создания.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Полная модель заказа.</returns>
    Task<OrderFullDto?> CreateAsync(OrderCreateDto dto, CancellationToken cancellationToken);
    
    /// <summary>
    /// Получает заказ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Информация о заказе.</returns>
    Task<OrderFullDto?> GetById(int id, CancellationToken cancellationToken);
}