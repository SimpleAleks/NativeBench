using Mediator;
using NativeBench.Contracts.Contexts.Users;

namespace NativeBench.Applications.Handlers.Contexts.Users.GetOrderStatistic;

/// <summary>
/// Запрос на получение статистики пользователя по заказам.
/// </summary>
public class GetOrderStatisticRequest(int id) : IRequest<UserOrdersStatisticDto?>
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public int Id { get; } = id;
}