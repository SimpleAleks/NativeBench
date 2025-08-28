using NativeBench.Application.Contexts.Users.Repositories;
using NativeBench.Contracts.Contexts.Users;

namespace NativeBench.Application.Contexts.Users.Services;

/// <summary>
/// Сервис работы с пользователями.
/// </summary>
public interface IUserService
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

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    /// <summary>
    /// Инициализирует экземпляр <see cref="UserService"/>.
    /// </summary>
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc />
    public Task<UserOrdersStatisticDto?> GetOrdersStatistic(int id, CancellationToken cancellationToken)
    {
        return _userRepository.GetOrdersStatistic(id, cancellationToken);
    }

    /// <inheritdoc />
    public Task UpdateBalanceAsync(int id, decimal balance, CancellationToken cancellationToken)
    {
        return _userRepository.UpdateBalanceAsync(id, balance, cancellationToken);
    }

    /// <inheritdoc />
    public Task<decimal?> GetBalanceAsync(int id, CancellationToken cancellationToken)
    {
        return _userRepository.GetBalanceAsync(id, cancellationToken);
    }
}