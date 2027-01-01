using api.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseModule.Application.Authorization;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ActivateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.AddAllowedChildToLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ArchiveLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.CreateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeactivateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeleteLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DisableStorageStock;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.EnableStorageStock;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.RemoveAllowedChildToLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Commands.UpdateLocationType;
using WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeById;
using WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeByName;
using WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypes;

namespace api.Controllers.Warehouses;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LocationTypesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(WarehousePermissions.LocationTypesView)]
    public async Task<ActionResult<ICollection<LocationTypeResponse>>> GetLocationTypes(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationTypesQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(WarehousePermissions.LocationTypesView)]
    public async Task<ActionResult<LocationTypeDetailsResponse>> GetLocationTypeById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationTypeByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("name")]
    [HasPermission(WarehousePermissions.LocationTypesView)]
    public async Task<ActionResult<LocationTypeDetailsResponse>> GetLocationTypeByName(
        [FromQuery] string name,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLocationTypeByNameQuery(name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(WarehousePermissions.LocationTypesCreate)]
    public async Task<ActionResult<LocationTypeResponse>> CreateLocationType(
        [FromBody] CreateLocationTypeRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreateLocationTypeCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}")]
    [HasPermission(WarehousePermissions.LocationTypesUpdate)]
    public async Task<ActionResult<LocationTypeResponse>> UpdateLocationType(
        [FromRoute] Guid id,
        [FromBody] UpdateLocationTypeRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdateLocationTypeCommand(id, request, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [HasPermission(WarehousePermissions.LocationTypesUpdate)]
    public async Task<IActionResult> ActivateLocationType(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivateLocationTypeCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [HasPermission(WarehousePermissions.LocationTypesUpdate)]
    public async Task<IActionResult> DeactivateLocationType(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivateLocationTypeCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/archive")]
    [HasPermission(WarehousePermissions.LocationTypesUpdate)]
    public async Task<IActionResult> ArchiveLocationType(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ArchiveLocationTypeCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/enable-storage-stock")]
    [HasPermission(WarehousePermissions.LocationTypesUpdate)]
    public async Task<ActionResult<LocationTypeResponse>> EnableStorageStock(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new EnableStorageStockCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/disable-storage-stock")]
    [HasPermission(WarehousePermissions.LocationTypesUpdate)]
    public async Task<ActionResult<LocationTypeResponse>> DisableStorageStock(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DisableStorageStockCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{id:guid}/allowed-children/{allowedChildId:guid}")]
    [HasPermission(WarehousePermissions.LocationTypesManageRules)]
    public async Task<IActionResult> AddAllowedChild(
        [FromRoute] Guid id,
        [FromRoute] Guid allowedChildId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(
            new AddAllowedChildToLocationTypeCommand(id, allowedChildId, userId),
            cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}/allowed-children/{allowedChildId:guid}")]
    [HasPermission(WarehousePermissions.LocationTypesManageRules)]
    public async Task<IActionResult> RemoveAllowedChild(
        [FromRoute] Guid id,
        [FromRoute] Guid allowedChildId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(
            new RemoveAllowedChildToLocationTypeCommand(id, allowedChildId, userId),
            cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(WarehousePermissions.LocationTypesDelete)]
    public async Task<IActionResult> DeleteLocationType(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteLocationTypeCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }
}
