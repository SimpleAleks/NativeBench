using Mediator;
using NativeBench.Application.Contexts.Users.Services;
using NativeBench.Contracts.Contexts.Users;

namespace NativeBench.Applications.Handlers.Contexts.Users.GetOrderStatistic;

/// <inheritdoc />
public class GetOrderStatisticRequestHandler : IRequestHandler<GetOrderStatisticRequest, UserOrdersStatisticDto?>
{
    private readonly IUserService _userService;

    /// <summary>
    /// Инициализирует экземпляр <see cref="GetOrderStatisticRequestHandler"/>.
    /// </summary>
    public GetOrderStatisticRequestHandler(IUserService userService)
    {
        _userService = userService;
    }

    /// <inheritdoc />
    public async ValueTask<UserOrdersStatisticDto?> Handle(GetOrderStatisticRequest request, CancellationToken cancellationToken)
    {
        return await _userService.GetOrdersStatistic(request.Id, cancellationToken);
    }
}