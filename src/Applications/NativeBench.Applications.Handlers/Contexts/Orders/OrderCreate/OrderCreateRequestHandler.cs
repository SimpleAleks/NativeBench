using MediatR;
using NativeBench.Application.Contexts.Orders.Services;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Applications.Handlers.Contexts.Orders.OrderCreate;

/// <inheritdoc />
public class OrderCreateRequestHandler : IRequestHandler<OrderCreateRequest, OrderFullDto?>
{
    private readonly IOrderService _orderService;

    /// <summary>
    /// Инициализирует экземпляр <see cref="OrderCreateRequestHandler"/>.
    /// </summary>
    public OrderCreateRequestHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <inheritdoc />
    public Task<OrderFullDto?> Handle(OrderCreateRequest request, CancellationToken cancellationToken)
    {
        return _orderService.CreateAsync(request.Request, cancellationToken);
    }
}