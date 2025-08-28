using NativeBench.Application.Contexts.Users.Repositories;
using NativeBench.Contracts.Contexts.Users;

namespace NativeBench.Application.Contexts.Users.Services;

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