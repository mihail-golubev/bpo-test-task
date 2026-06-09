using BpoTestTask.Application.Orders.Commands.CancelOrder;
using BpoTestTask.Application.Orders.Commands.CreateOrder;
using BpoTestTask.Application.Orders.Models;
using BpoTestTask.Application.Orders.Queries.GetMyOrders;
using BpoTestTask.Application.Orders.Queries.GetOrderById;
using BpoTestTask.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BpoTestTask.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.OrdersRead)]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetMyOrders(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMyOrdersQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionCodes.OrdersRead)]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.OrdersCreate)]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var items = request.Items
            .Select(x => new CreateOrderItemDto(x.ProductId, x.Quantity))
            .ToList();

        var result = await mediator.Send(new CreateOrderCommand(items), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = PermissionCodes.OrdersCancel)]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelOrderCommand(id), cancellationToken);
        return Ok(result);
    }
}

public record CreateOrderRequest(IReadOnlyList<CreateOrderItemRequest> Items);

public record CreateOrderItemRequest(Guid ProductId, int Quantity);
