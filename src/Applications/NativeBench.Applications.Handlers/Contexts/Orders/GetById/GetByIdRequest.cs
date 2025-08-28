using MediatR;
using NativeBench.Application.Contexts.Orders.Services;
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

/// <inheritdoc />
public class GetByIdRequestHandler : IRequestHandler<GetByIdRequest, OrderFullDto?>
{
    private readonly IOrderService _orderService;

    /// <summary>
    /// Инициализирует экземпляр <see cref="GetByIdRequestHandler"/>.
    /// </summary>
    public GetByIdRequestHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <inheritdoc />
    public Task<OrderFullDto?> Handle(GetByIdRequest request, CancellationToken cancellationToken)
    {
        return _orderService.GetById(request.Id, cancellationToken);
    }
}