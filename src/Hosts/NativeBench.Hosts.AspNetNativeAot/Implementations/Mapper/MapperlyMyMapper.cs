using NativeBench.Application.Mapper;
using NativeBench.Contracts.Contracts.Orders;
using NativeBench.Contracts.Contracts.Products;
using NativeBench.Contracts.Contracts.Users;
using NativeBench.Contracts.Domain;
using Riok.Mapperly.Abstractions;

namespace NativeBench.Hosts.AspNetNativeAot.Implementations.Mapper;

[Mapper(
    EnumMappingStrategy = EnumMappingStrategy.ByName,
    EnumNamingStrategy = EnumNamingStrategy.PascalCase
)]
public partial class MapperlyMyMapper : IMyMapper
{
    [MapProperty(nameof(Order.Status), nameof(OrderFullDto.StatusContracts))]
    [MapperIgnoreSource(nameof(Order.UserId))]
    private partial OrderFullDto MapToOrderFullDto(Order order);
    
    [MapProperty(nameof(Order.Status), nameof(UserOrderShortDto.StatusContracts))]
    [MapperIgnoreSource(nameof(Order.User))]
    [MapperIgnoreSource(nameof(Order.UserId))]
    private partial UserOrderShortDto MapToUserOrderShortDto(Order order);
    
    [MapperIgnoreSource(nameof(Product.Description))]
    private partial ProductShortDto MapToProductShortDto(Product product);

    [MapperIgnoreSource(nameof(User.RegisteredAt))]
    [MapperIgnoreSource(nameof(User.Orders))]
    private partial UserDto MapToUserDto(User user);
    
    private partial UserWithOrdersDto MapToUserWithOrderDto(User user);
    
    public partial TDestination? Map<TSource, TDestination>(TSource? source);
}