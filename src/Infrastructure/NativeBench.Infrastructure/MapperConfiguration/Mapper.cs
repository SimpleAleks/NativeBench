using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Application.Mappers;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Infrastructure.MapperConfiguration;

public class Mapper : IMapper
{
    private readonly TimeProvider _timeProvider;
    
    public Mapper(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public OrderCreateModel Map(OrderCreateDto dto, OrderStatusContracts status, decimal totalPrice)
        => StaticMapper.Map(dto, status, totalPrice, UtcNow);

    public TDestination Map<TSource, TDestination>(TSource source)
        => StaticMapper.Map<TSource, TDestination>(source);
    
    private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;
}