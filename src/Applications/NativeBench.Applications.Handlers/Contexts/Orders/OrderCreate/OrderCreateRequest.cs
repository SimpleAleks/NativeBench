using Mediator;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Applications.Handlers.Contexts.Orders.OrderCreate;

/// <summary>
/// Запрос на создание заказа.
/// </summary>
public class OrderCreateRequest(OrderCreateDto request) : IRequest<OrderFullDto?>
{
    public OrderCreateDto Request { get; } = request;
}