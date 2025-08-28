using Microsoft.EntityFrameworkCore;
using NativeBench.Application.Contexts.Users.Repositories;
using NativeBench.Application.Mappers;
using NativeBench.Contracts.Contexts.Users;
using NativeBench.Domain.Contexts.Users;
using NativeBench.Infrastructure.MapperConfiguration;
using NativeBench.Infrastructure.Repositories;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Users.Repositories;

/// <inheritdoc />
public class UserRepository : IUserRepository
{
    private readonly IRepository<User> _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Инициализирует экземпляр <see cref="UserRepository"/>.
    /// </summary>
    public UserRepository(IRepository<User> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <inheritdoc />
    public Task<UserOrdersStatisticDto?> GetOrdersStatistic(int id, CancellationToken cancellationToken)
    {
        return _repository.Query()
            .Where(x => x.Id == id)
            .ProjectTo<User, UserOrdersStatisticDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task UpdateBalanceAsync(int id, decimal balance, CancellationToken cancellationToken)
    {
        return _repository.Query()
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(
                user => user.SetProperty(u => u.Balance, balance),
                cancellationToken
            );
    }

    public Task<decimal?> GetBalanceAsync(int id, CancellationToken cancellationToken)
    {
        return _repository.Query()
            .Where(u => u.Id == id)
            .Select(u => (decimal?)u.Balance)
            .FirstOrDefaultAsync(cancellationToken);
    }
}