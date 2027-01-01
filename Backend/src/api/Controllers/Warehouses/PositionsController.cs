using api.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseModule.Application.Authorization;
using WarehouseModule.Application.DTOs.PositionDTOs.Requests;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;
using WarehouseModule.Application.Features.PositionFeatures.Commands.ActivatePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.Create;
using WarehouseModule.Application.Features.PositionFeatures.Commands.DeactivatePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.DeletePosition;
using WarehouseModule.Application.Features.PositionFeatures.Commands.UpdatePositionName;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetAllPositions;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionById;
using WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionByName;

namespace api.Controllers.Warehouses;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PositionsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(WarehousePermissions.PositionsView)]
    public async Task<ActionResult<ICollection<PositionResponse>>> GetAllPositions(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllPositionsQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(WarehousePermissions.PositionsView)]
    public async Task<ActionResult<PositionDetailsResponse>> GetPositionById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPositionByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("name")]
    [HasPermission(WarehousePermissions.PositionsView)]
    public async Task<ActionResult<PositionDetailsResponse>> GetPositionByName(
        [FromQuery] string name,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPositionByNameQuery(name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(WarehousePermissions.PositionsCreate)]
    public async Task<ActionResult<PositionResponse>> CreatePosition(
        [FromBody] CreatePositionRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreatePositionCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/name")]
    [HasPermission(WarehousePermissions.PositionsUpdate)]
    public async Task<IActionResult> UpdatePositionName(
        [FromRoute] Guid id,
        [FromQuery] string name,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdatePositionNameCommand(id, userId, name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [HasPermission(WarehousePermissions.PositionsUpdate)]
    public async Task<IActionResult> ActivatePosition(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivatePositionCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [HasPermission(WarehousePermissions.PositionsUpdate)]
    public async Task<IActionResult> DeactivatePosition(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivatePositionCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(WarehousePermissions.PositionsDelete)]
    public async Task<IActionResult> DeletePosition(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeletePositionCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }
}
