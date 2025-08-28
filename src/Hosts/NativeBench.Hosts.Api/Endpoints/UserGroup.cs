using Mediator;
using Microsoft.AspNetCore.Mvc;
using NativeBench.Applications.Handlers.Contexts.Users.GetOrderStatistic;

namespace NativeBench.Hosts.Api.Endpoints;

public static class UserGroup
{
    /// <summary>
    /// Маппит группу эндпоинтов, отвечающих за пользователей.
    /// </summary>
    public static IEndpointRouteBuilder MapUserGroup(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("User")
            .MapGetOrderStatistic()
            ;
        return endpoints;
    }

    /// <summary>
    /// Получить статистику заказов пользователя.
    /// </summary>
    private static IEndpointRouteBuilder MapGetOrderStatistic(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("{id:int}/order-statistic", InternalGetOrderStatistic)
            .WithDisplayName("Получить статистику по заказам")
            .WithDescription("Получает статистику по заказам по идентификатору пользователя. Кол-во товаров, заказанных за всё время")
            ;
        return endpoints;

        async Task<IResult> InternalGetOrderStatistic(
            [FromRoute] int id,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken
        )
        {
            var result = await mediator.Send(new GetOrderStatisticRequest(id),  cancellationToken);
            return Results.Ok(result);
        }
    }
}