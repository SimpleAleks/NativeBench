using Microsoft.AspNetCore.Mvc;
using NativeBench.Application.Mapper;
using NativeBench.Contracts.Contracts.Orders;
using NativeBench.Contracts.Contracts.Products;
using NativeBench.Contracts.Domain;

namespace NativeBench.Hosts.AspNetNativeAot.Endpoints;

public static class MappingGroup
{
    public static IEndpointRouteBuilder MapMapping(this IEndpointRouteBuilder builder)
    {
        builder.MapGroup("mapping")
            .PostMapping()
            ;

        return builder;
    }

    private static IEndpointRouteBuilder PostMapping(this IEndpointRouteBuilder builder)
    {
        IResult Internal([FromBody] Order? order, [FromServices] IMyMapper mapper)
        {
            var orderFullDto = mapper.Map<Order, OrderFullDto>(order);
            return Results.Ok(orderFullDto);
        }

        builder.MapPost("post", Internal);
        return builder;
    }

    private static IEndpointRouteBuilder Post2Mapping(this IEndpointRouteBuilder builder)
    {
        IResult Internal([FromBody] Product? order, [FromServices] IMyMapper mapper)
        {
            var orderFullDto = mapper.Map<Product, ProductShortDto>(order);
            return Results.Ok(orderFullDto);
        }

        builder.MapPost("post2", Internal);
        return builder;
    }

    private static IEndpointRouteBuilder GetMapping(this IEndpointRouteBuilder builder)
    {
        IResult Internal(Guid productId, [FromServices] IMyMapper mapper)
        {
            var product = new Product
            {
                Id = productId,
                Description = string.Empty,
                Name = string.Empty,
                Price = decimal.Zero,
            };
            var productShortDto = mapper.Map<Product, ProductShortDto>(product);
            return Results.Ok(productShortDto);
        }

        builder.MapGet("get", Internal);
        return builder;
    }
}