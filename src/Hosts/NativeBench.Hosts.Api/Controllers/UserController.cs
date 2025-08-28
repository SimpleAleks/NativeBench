using MediatR;
using Microsoft.AspNetCore.Mvc;
using NativeBench.Applications.Handlers.Contexts.Users.GetOrderStatistic;

namespace NativeBench.Hosts.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Инициализирует экземпляр <see cref="UserController"/>.
    /// </summary>
    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:int}/order-statistic")]
    public async Task<IActionResult> GetOrderStatisticAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderStatisticRequest(id), cancellationToken);
        return Ok(result);
    }
}