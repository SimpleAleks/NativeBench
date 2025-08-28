using Mediator;
using NativeBench.Application.Contexts.Orders.Services;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Applications.Handlers.Contexts.Orders.GetById;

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
    public async ValueTask<OrderFullDto?> Handle(GetByIdRequest request, CancellationToken cancellationToken)
    {
        return await _orderService.GetById(request.Id, cancellationToken);
    }
}