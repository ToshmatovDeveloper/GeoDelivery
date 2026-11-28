using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tracking.Application.Features;
using Tracking.Application.Features.DTOs;

namespace Tracking.Presenters;

[ApiController]
[Route("api/tracking")]
public class TrackingController(IMediator mediator) : ControllerBase
{
    [HttpPost("couriers/{courierId:guid}/location")]
    public async Task<ActionResult<Guid>> UpdateCourierLocation(
        [FromRoute] Guid courierId,
        [FromBody] UpdateCourierLocationRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCourierLocationCommand(
            CourierId: courierId,
            OrderId: request.OrderId,
            Latitude: request.Latitude,
            Longitude: request.Longitude);

        var pointId = await mediator.Send(command, cancellationToken);

        return Ok(pointId);
    }
    
    [HttpGet("orders/{orderId:guid}/track")]
    public async Task<ActionResult<DeliveryTrackDto>> GetActiveDeliveryTrack(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        var track = await mediator.Send(new GetActiveDeliveryTrackQuery(orderId), cancellationToken);

        if (track is null)
        {
            return NotFound(new { Message = $"Трек для заказа {orderId} не найден." });
        }

        return Ok(track);
    }
}

public record UpdateCourierLocationRequest(
    Guid? OrderId,
    double Latitude,
    double Longitude);