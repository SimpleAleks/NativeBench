using Microsoft.EntityFrameworkCore;
using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Application.Contexts.Orders.Repositories;
using NativeBench.Application.Mappers;
using NativeBench.Contracts.Contexts.Orders;
using NativeBench.Domain.Contexts.Orders;
using NativeBench.Infrastructure.MapperConfiguration;
using NativeBench.Infrastructure.Repositories;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Orders.Repositories;

/// <inheritdoc />
public class OrderRepository : IOrderRepository
{
    private readonly IRepository<Order> _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Инициализирует экземпляр <see cref="OrderRepository"/>.
    /// </summary>
    public OrderRepository(
        IRepository<Order> repository,
        IMapper mapper
    )
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <inheritdoc />
    public Task<OrderFullDto?> GetById(int id, CancellationToken cancellationToken)
    {
        return _repository.Query()
            .Where(x => x.Id == id)
            .ProjectTo<Order, OrderFullDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(OrderCreateModel createModel, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<OrderCreateModel, Order>(createModel);
        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}