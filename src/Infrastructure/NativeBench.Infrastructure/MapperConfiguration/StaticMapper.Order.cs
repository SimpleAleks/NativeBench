using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Contracts.Contexts.Orders;
using NativeBench.Domain.Contexts.Orders;
using Riok.Mapperly.Abstractions;

namespace NativeBench.Infrastructure.MapperConfiguration;

public static partial class StaticMapper
{
    public static partial IQueryable<OrderFullDto> ProjectToOrderFullDto(this IQueryable<Order> source);
    
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(nameof(Order.Status), nameof(OrderFullDto.State))]
    private static partial OrderFullDto MapToOrderFullDto(Order source);
    
    [MapperIgnoreSource(nameof(OrderCreateDto.Products))]
    public static partial OrderCreateModel Map(OrderCreateDto dto, OrderStatusContracts status, decimal totalPrice, DateTime createdAt);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapperIgnoreTarget(nameof(Order.Id))]
    [MapperIgnoreTarget(nameof(Order.Products))]
    [MapperIgnoreTarget(nameof(Order.OrderItems))]
    [MapperIgnoreTarget(nameof(Order.User))]
    private static partial Order MapToOrder(OrderCreateModel model);

    [UserMapping(Default = false)]
    private static OrderStatusContracts MapOrderStatusContracts(OrderStatus orderStatusContracts) 
        => (OrderStatusContracts)orderStatusContracts;
}