using Mediator;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Applications.Handlers.Contexts.Orders.GetById;

/// <summary>
/// Запрос на получение заказа по идентификатору.
/// </summary>
public class GetByIdRequest(int id) : IRequest<OrderFullDto?>
{
    /// <summary>
    /// Идентификатор заказа.
    /// </summary>
    public int Id { get; } = id;
}