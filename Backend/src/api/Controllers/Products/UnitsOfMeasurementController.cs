using api.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Activate;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.AddProductToUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.CreateUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Deactivate;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveProductToUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveUnit;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.UpdateUnitInfo;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetAllUnits;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitById;
using ProductModule.Application.Features.UnitOfMeasurementFeatures.Queries.GetUnitByName;

namespace api.Controllers.Products;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UnitsOfMeasurementController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.View)]
    public async Task<IActionResult> GetAllUnits(CancellationToken cancellationToken)
    {
        var units = await sender.Send(new GetAllUnitsQuery(), cancellationToken);
        return Ok(units);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.View)]
    public async Task<ActionResult<UnitOfMeasurementDetailsResponse>> GetUnitById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetUnitByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("name")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.View)]
    public async Task<ActionResult<UnitOfMeasurementDetailsResponse>> GetUnitByName([FromQuery] string name, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetUnitByTitleQuery(name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.Create)]
    public async Task<ActionResult<UnitOfMeasurementResponse>> CreateUnit(
        [FromBody] CreateUnitOfMeasurementRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreateUnitOfMeasurementCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.Update)]
    public async Task<ActionResult<UnitOfMeasurementResponse>> UpdateUnit(
        [FromRoute] Guid id,
        [FromBody] UpdateUnitOfMeasurementRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdateUnitOfMeasurementCommand(userId, id, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.Update)]
    public async Task<IActionResult> ActivateUnit([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivateUnitOfMeasurmentCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.Update)]
    public async Task<IActionResult> DeactivateUnit([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivateUnitOfMeasurementCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.Delete)]
    public async Task<IActionResult> RemoveUnit([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();
        var result = await sender.Send(new RemoveUnitOfMeasurementCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{unitId:guid}/products/{productId:int}")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.ManageProducts)]
    public async Task<IActionResult> AddProductToUnit(
        [FromRoute] Guid unitId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new AddProductToCommand(productId, unitId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{unitId:guid}/products/{productId:int}")]
    [Authorize(Policy = PermissionNames.UnitsOfMeasurement.ManageProducts)]
    public async Task<IActionResult> RemoveProductFromUnit(
        [FromRoute] Guid unitId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new RemoveProductToUnitCommand(productId, unitId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

}
