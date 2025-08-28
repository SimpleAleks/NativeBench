using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Application.Mappers;

/// <summary>
/// Маппер.
/// </summary>
public interface IMapper
{    
    /// <summary>
    /// Обобщённый маппинг.
    /// </summary>
    /// <param name="source">Объект исходного типа.</param>
    /// <typeparam name="TSource">Исходный тип.</typeparam>
    /// <typeparam name="TDestination">Целевой тип.</typeparam>
    /// <returns>Объект целевого типа.</returns>
    TDestination Map<TSource, TDestination>(TSource source);

    /// <summary>
    /// Маппинг <see cref="OrderCreateDto"/> в <see cref="OrderCreateModel"/>.
    /// </summary>
    /// <param name="dto">Модель.</param>
    /// <param name="status">Статус заказа.</param>
    /// <param name="totalPrice">Итоговая цена.</param>
    /// <returns>Модель создания заказа.</returns>
    OrderCreateModel Map(OrderCreateDto dto, OrderStatusContracts status, decimal totalPrice);
}