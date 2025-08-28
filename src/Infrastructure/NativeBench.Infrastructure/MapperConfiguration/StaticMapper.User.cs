using NativeBench.Contracts.Contexts.Users;
using NativeBench.Domain.Contexts.Orders;
using NativeBench.Domain.Contexts.Users;
using Riok.Mapperly.Abstractions;

namespace NativeBench.Infrastructure.MapperConfiguration;

public partial class StaticMapper
{
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    private static partial UserDto MapToUserDto(User user);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(nameof(User.Orders), nameof(UserOrdersStatisticDto.Statistics), Use = nameof(MapToProductNameCountDto))]
    [MapProperty(nameof(User.Orders), nameof(UserOrdersStatisticDto.TotalPrice), Use = nameof(MapToDecimal))]
    private static partial UserOrdersStatisticDto MapToUserOrderStatisticsDto(User user);
    private static partial IQueryable<UserOrdersStatisticDto> ProjectToUserOrderStatisticsDto(this IQueryable<User> users);

    private static IEnumerable<ProductNameCountDto> MapToProductNameCountDto(ICollection<Order>? orders)
        => orders!
            .SelectMany(o => o.OrderItems!)
            .GroupBy(k => new { k.Product!.Id, k.Product.Name })
            .Select(x => new ProductNameCountDto
            {
                Id = x.Key.Id,
                Name = x.Key.Name,
                Quantity = x.Sum(oi => oi.Quantity),
            });

    private static decimal MapToDecimal(ICollection<Order>? orders)
        => orders!.Sum(x => x.TotalPrice);
}