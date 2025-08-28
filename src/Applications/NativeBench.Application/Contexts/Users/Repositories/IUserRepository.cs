using NativeBench.Contracts.Contexts.Users;

namespace NativeBench.Application.Contexts.Users.Repositories;

/// <summary>
/// Сервис работы с пользователями.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Получает статистику по заказам.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Статистика пользователя по заказам.</returns>
    Task<UserOrdersStatisticDto?> GetOrdersStatistic(int id, CancellationToken cancellationToken);
    
    /// <summary>
    /// Обновляет баланс пользователя.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="balance">Баланс.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateBalanceAsync(int id, decimal balance, CancellationToken cancellationToken);

    /// <summary>
    /// Получает баланс пользователя.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<decimal?> GetBalanceAsync(int id, CancellationToken cancellationToken);
}