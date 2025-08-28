using System.Linq.Expressions;
using AutoMapper;
using NativeBench.Contracts.Contexts.Users;
using NativeBench.Domain.Contexts.Users;

namespace NativeBench.Infrastructure.ComponentRegistrar.MapperProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>();

        CreateMap<User, UserOrdersStatisticDto>()
            .ForMember(d => d.Statistics, map => map.MapFrom(UserStatistic))
            .ForMember(d => d.TotalPrice, map => map.MapFrom(UserOrdersTotalPrice))
            ;
    }

    private static readonly Expression<Func<User, IEnumerable<ProductNameCountDto>>> UserStatistic =
        user =>
            user.Orders!
                .SelectMany(o => o.OrderItems!)
                .GroupBy(k => new { k.Product!.Id, k.Product.Name })
                .Select(x => new ProductNameCountDto
                {
                    Id = x.Key.Id,
                    Name = x.Key.Name,
                    Quantity = x.Sum(oi => oi.Quantity),
                })
                ;
    
    private static readonly Expression<Func<User, decimal>> UserOrdersTotalPrice = 
        user => user.Orders!.Sum(x => x.TotalPrice);
}