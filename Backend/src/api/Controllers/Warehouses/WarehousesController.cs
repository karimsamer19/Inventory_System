using api.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseModule.Application.Authorization;
using WarehouseModule.Application.DTOs.WarehouseDTOs;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.ActivateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.ArchiveWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.ChangeWarehouseAddress;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.CreateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeactivateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeleteWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.RestoreWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Commands.UpdateWarehouse;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByCode;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseById;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByName;
using WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouses;

namespace api.Controllers.Warehouses;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WarehousesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(WarehousePermissions.WarehousesView)]
    public async Task<ActionResult<ICollection<WarehouseResponse>>> GetWarehouses(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarehousesQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(WarehousePermissions.WarehousesView)]
    public async Task<ActionResult<WarehouseDetailsResponse>> GetWarehouseById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarehouseByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("name")]
    [HasPermission(WarehousePermissions.WarehousesView)]
    public async Task<ActionResult<WarehouseDetailsResponse>> GetWarehouseByName(
        [FromQuery] string name,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarehouseByNameQuery(name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("code")]
    [HasPermission(WarehousePermissions.WarehousesView)]
    public async Task<ActionResult<WarehouseDetailsResponse>> GetWarehouseByCode(
        [FromQuery] string code,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarehouseByCodeQuery(code), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(WarehousePermissions.WarehousesCreate)]
    public async Task<ActionResult<WarehouseResponse>> CreateWarehouse(
        [FromBody] CreateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreateWarehouseCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}")]
    [HasPermission(WarehousePermissions.WarehousesUpdate)]
    public async Task<ActionResult<WarehouseResponse>> UpdateWarehouse(
        [FromRoute] Guid id,
        [FromBody] UpdateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdateWarehouseCommand(id, request, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/address")]
    [HasPermission(WarehousePermissions.WarehousesUpdate)]
    public async Task<ActionResult<WarehouseResponse>> ChangeWarehouseAddress(
        [FromRoute] Guid id,
        [FromBody] AddressDto address,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeWarehouseAddressCommand(id, address, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [HasPermission(WarehousePermissions.WarehousesUpdate)]
    public async Task<IActionResult> ActivateWarehouse(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivateWarehouseCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [HasPermission(WarehousePermissions.WarehousesUpdate)]
    public async Task<IActionResult> DeactivateWarehouse(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivateWarehouseCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/archive")]
    [HasPermission(WarehousePermissions.WarehousesUpdate)]
    public async Task<IActionResult> ArchiveWarehouse(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ArchiveWarehouseCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/restore")]
    [HasPermission(WarehousePermissions.WarehousesUpdate)]
    public async Task<IActionResult> RestoreWarehouse(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new RestoreWarehouseCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(WarehousePermissions.WarehousesDelete)]
    public async Task<IActionResult> DeleteWarehouse(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteWarehouseCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }
}
