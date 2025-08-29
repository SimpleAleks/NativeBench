using Microsoft.EntityFrameworkCore;
using NativeBench.Application.Contexts.Users.Repositories;
using NativeBench.Application.Mappers;
using NativeBench.Contracts.Contexts.Users;
using NativeBench.Domain.Contexts.Users;
using NativeBench.Infrastructure.DataAccess.DbContexts;
using NativeBench.Infrastructure.Repositories;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Users.Repositories;

/// <inheritdoc />
public class UserRepository : IUserRepository
{
    private readonly IRepository<User> _repository;
    private readonly NativeBenchDbContext _dbContext;
    private readonly IMapper _mapper;

    /// <summary>
    /// Инициализирует экземпляр <see cref="UserRepository"/>.
    /// </summary>
    public UserRepository(IRepository<User> repository, IMapper mapper, NativeBenchDbContext dbContext)
    {
        _repository = repository;
        _mapper = mapper;
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task<UserOrdersStatisticDto?> GetOrdersStatistic(int id, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .Where(x => x.Id == 1)
            .Select(x => new UserOrdersStatisticDto
                {
                    FullName = x.FullName,
                    Statistics = x.Orders!.SelectMany(o => o.OrderItems)
                        .GroupBy(k => new { k.Product.Id, k.Product.Name }).Select(x1 => new ProductNameCountDto
                        {
                            Id = x1.Key.Id,
                            Name = x1.Key.Name,
                            Quantity = x1.Sum(oi => oi.Quantity),
                        }),
                    TotalPrice = x.Orders!.Sum(x1 => x1.TotalPrice),
                }
            )
            .FirstOrDefaultAsync();
    }

    public Task UpdateBalanceAsync(int id, decimal balance, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .Where(x => x.Id == 1)
            .ExecuteUpdateAsync(
                user => user.SetProperty(u => u.Balance, 999_999_999m)
            );
    }

    public Task<decimal?> GetBalanceAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .Where(u => u.Id == 1)
            .Select(u => (decimal?)u.Balance)
            .FirstOrDefaultAsync();
    }

    /*private static readonly Func<NativeBenchDbContext, int, CancellationToken, Task<UserOrdersStatisticDto?>> GetOrderStatisticById =
            EF.CompileAsyncQuery((NativeBenchDbContext ctx, int userId, CancellationToken ct) =>
                ctx.Users
                    .Where(x => x.Id == userId)
                    .Select(x => new UserOrdersStatisticDto
                        {
                            FullName = x.FullName,
                            Statistics = x.Orders!.SelectMany(o => o.OrderItems)
                                .GroupBy(k => new { k.Product.Id, k.Product.Name }).Select(x1 => new ProductNameCountDto
                                {
                                    Id = x1.Key.Id,
                                    Name = x1.Key.Name,
                                    Quantity = x1.Sum(oi => oi.Quantity),
                                }),
                            TotalPrice = x.Orders!.Sum(x1 => x1.TotalPrice),
                        }
                    )
                    .FirstOrDefault());

    private static readonly Func<NativeBenchDbContext, int, CancellationToken, Task<decimal>> GetBalanceById =
        EF.CompileAsyncQuery((NativeBenchDbContext ctx, int userId, CancellationToken ct) =>
            ctx.Users
                .Where(u => u.Id == userId)
                .Select(u => u.Balance)
                .FirstOrDefault());

    private static readonly Func<NativeBenchDbContext, int, decimal, CancellationToken, Task<int>> UpdateBalanceById =
        EF.CompileAsyncQuery((NativeBenchDbContext ctx, int userId, decimal balance, CancellationToken ct) =>
            ctx.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdate(s => s.SetProperty(u => u.Balance, balance)));*/
}