using Mediator;
using Microsoft.AspNetCore.Mvc;
using NativeBench.Applications.Handlers.Contexts.Orders.GetById;
using NativeBench.Applications.Handlers.Contexts.Orders.OrderCreate;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Hosts.Api.Endpoints;

/// <summary>
/// Маппит группу эндпоинтов, отвечающих за заказы.
/// </summary>
public static class OrderGroup
{
    /// <summary>
    /// Маппит группу эндпоинтов, отвечающих за заказы.
    /// </summary>
    public static IEndpointRouteBuilder MapOrderGroup(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("Order")
            .MapGetById()
            .MapCreate()
            ;
        return endpoints;
    }

    /// <summary>
    /// Получать информацию о заказе по идентификатору.
    /// </summary>
    private static IEndpointRouteBuilder MapGetById(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("{id:int}", InternalGetById)
            .Produces<OrderFullDto>()
            .WithDisplayName("Получить информацию о заказе")
            .WithDescription("Получает информацию о заказе по идентификатору")
            ;

        return endpoints;

        async Task<IResult> InternalGetById(
            [FromRoute] int id,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetByIdRequest(id), cancellationToken);
            return Results.Ok(result);
        }
    }

    /// <summary>
    /// Создаёт заказ.
    /// </summary>
    private static IEndpointRouteBuilder MapCreate(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(string.Empty, InternalCreate)
            .Produces<OrderFullDto>()
            .WithDisplayName("Создать заказ")
            .WithDescription("Создаёт заказ")
            ;

        return endpoints;

        async Task<IResult> InternalCreate(
            [FromBody] OrderCreateDto orderCreateDto,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new OrderCreateRequest(orderCreateDto), cancellationToken);
            return Results.Ok(result);
        }
    }
}