using MediatR;
using Microsoft.AspNetCore.Mvc;
using NativeBench.Applications.Handlers.Contexts.Orders.GetById;
using NativeBench.Applications.Handlers.Contexts.Orders.OrderCreate;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Hosts.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Инициализирует экземпляр <see cref="OrderController"/>.
    /// </summary>
    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetByIdRequest(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderCreateDto request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new OrderCreateRequest(request), cancellationToken);
        return Ok(result);
    }
}