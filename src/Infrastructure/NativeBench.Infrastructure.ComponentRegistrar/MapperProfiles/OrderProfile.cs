using AutoMapper;
using NativeBench.Application.Contexts.Orders.Models;
using NativeBench.Contracts.Contexts.Orders;
using NativeBench.Domain.Contexts.Orders;

namespace NativeBench.Infrastructure.ComponentRegistrar.MapperProfiles;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderFullDto>(MemberList.Destination)
            .ForMember(d => d.State, map => map.MapFrom(s => (OrderStatusContracts?)s.Status))
            ;

        CreateMap<OrderCreateDto, OrderCreateModel>(MemberList.Destination)
            .ForMember(d => d.Status, map => map.MapFrom(_ => OrderStatusContracts.Created))
            .ForMember(d => d.CreatedAt, map => map.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.TotalPrice, map => map.MapFrom((_, _, _, context) => context.Items[nameof(OrderCreateModel.TotalPrice)]))
            ;
        
        CreateMap<OrderCreateModel, Order>(MemberList.Destination)
            ;
    }
}