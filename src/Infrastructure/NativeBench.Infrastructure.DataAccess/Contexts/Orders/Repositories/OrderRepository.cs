using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Application.Contexts.Orders.Repositories;
using NativeBench.Contracts.Contexts.Orders;
using NativeBench.Domain.Contexts.Orders;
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
            .ProjectTo<OrderFullDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(OrderCreateModel createModel, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Order>(createModel);
        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}