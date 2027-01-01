using api.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseModule.Application.Authorization;
using WarehouseModule.Application.DTOs.LocationDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ActivateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ArchiveLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationParent;
using WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationType;
using WarehouseModule.Application.Features.LocationFeatures.Commands.CreateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.DeactivateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.DeleteLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.RestoreLocation;
using WarehouseModule.Application.Features.LocationFeatures.Commands.UpdateLocation;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByCode;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationById;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByName;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationChildren;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocations;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByTypeId;
using WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationsByWarehouseId;

namespace api.Controllers.Warehouses;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LocationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(WarehousePermissions.LocationsView)]
    public async Task<ActionResult<ICollection<LocationResponse>>> GetLocations(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationsQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(WarehousePermissions.LocationsView)]
    public async Task<ActionResult<LocationDetailsResponse>> GetLocationById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("name")]
    [HasPermission(WarehousePermissions.LocationsView)]
    public async Task<ActionResult<LocationDetailsResponse>> GetLocationByName(
        [FromQuery] string name,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationByNameQuery(name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("code")]
    [HasPermission(WarehousePermissions.LocationsView)]
    public async Task<ActionResult<LocationDetailsResponse>> GetLocationByCode(
        [FromQuery] string code,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationByCodeQuery(code), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("warehouse/{warehouseId:guid}")]
    [HasPermission(WarehousePermissions.LocationsView)]
    public async Task<ActionResult<ICollection<LocationResponse>>> GetLocationsByWarehouseId(
        [FromRoute] Guid warehouseId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationsByWarehouseIdQuery(warehouseId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{parentLocationId:guid}/children")]
    [HasPermission(WarehousePermissions.LocationsView)]
    public async Task<ActionResult<ICollection<LocationResponse>>> GetLocationChildren(
        [FromRoute] Guid parentLocationId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationChildrenQuery(parentLocationId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("type/{locationTypeId:guid}")]
    [HasPermission(WarehousePermissions.LocationsView)]
    public async Task<ActionResult<ICollection<LocationResponse>>> GetLocationsByTypeId(
        [FromRoute] Guid locationTypeId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationsByTypeIdQuery(locationTypeId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(WarehousePermissions.LocationsCreate)]
    public async Task<ActionResult<LocationResponse>> CreateLocation(
        [FromBody] CreateLocationRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreateLocationCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}")]
    [HasPermission(WarehousePermissions.LocationsUpdate)]
    public async Task<ActionResult<LocationResponse>> UpdateLocation(
        [FromRoute] Guid id,
        [FromBody] UpdateLocationRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdateLocationCommand(id, request, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/parent")]
    [HasPermission(WarehousePermissions.LocationsUpdate)]
    public async Task<ActionResult<LocationResponse>> ChangeLocationParent(
        [FromRoute] Guid id,
        [FromQuery] Guid? parentLocationId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeLocationParentCommand(id, parentLocationId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/type/{locationTypeId:guid}")]
    [HasPermission(WarehousePermissions.LocationsUpdate)]
    public async Task<ActionResult<LocationResponse>> ChangeLocationType(
        [FromRoute] Guid id,
        [FromRoute] Guid locationTypeId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeLocationTypeCommand(id, locationTypeId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [HasPermission(WarehousePermissions.LocationsUpdate)]
    public async Task<IActionResult> ActivateLocation(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivateLocationCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [HasPermission(WarehousePermissions.LocationsUpdate)]
    public async Task<IActionResult> DeactivateLocation(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivateLocationCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/archive")]
    [HasPermission(WarehousePermissions.LocationsUpdate)]
    public async Task<IActionResult> ArchiveLocation(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ArchiveLocationCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/restore")]
    [HasPermission(WarehousePermissions.LocationsUpdate)]
    public async Task<IActionResult> RestoreLocation(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new RestoreLocationCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(WarehousePermissions.LocationsDelete)]
    public async Task<IActionResult> DeleteLocation(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteLocationCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }
}
