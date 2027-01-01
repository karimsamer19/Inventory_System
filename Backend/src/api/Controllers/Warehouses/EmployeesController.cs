using api.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseModule.Application.Authorization;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Requests;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.AssignEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ChangeEmployeePosition;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.DeleteEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.EndEmployeeAssignment;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ExtendEmployeeAssignment;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.ReactivateEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Commands.SuspendEmployee;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeById;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeByUserId;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployees;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByPositionId;
using WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByWarehouseId;

namespace api.Controllers.Warehouses;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class EmployeesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(WarehousePermissions.EmployeesView)]
    public async Task<ActionResult<ICollection<EmployeeResponse>>> GetEmployees(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEmployeesQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(WarehousePermissions.EmployeesView)]
    public async Task<ActionResult<EmployeeDetailsResponse>> GetEmployeeById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEmployeeByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("user/{userId}")]
    [HasPermission(WarehousePermissions.EmployeesView)]
    public async Task<ActionResult<EmployeeDetailsResponse>> GetEmployeeByUserId(
        [FromRoute] string userId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEmployeeByUserIdQuery(userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("warehouse/{warehouseId:guid}")]
    [HasPermission(WarehousePermissions.EmployeesView)]
    public async Task<ActionResult<ICollection<EmployeeResponse>>> GetEmployeesByWarehouseId(
        [FromRoute] Guid warehouseId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEmployeesByWarehouseIdQuery(warehouseId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("position/{positionId:guid}")]
    [HasPermission(WarehousePermissions.EmployeesView)]
    public async Task<ActionResult<ICollection<EmployeeResponse>>> GetEmployeesByPositionId(
        [FromRoute] Guid positionId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEmployeesByPositionIdQuery(positionId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(WarehousePermissions.EmployeesCreate)]
    public async Task<ActionResult<EmployeeResponse>> AssignEmployee(
        [FromBody] AssignEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        string? currentUserId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized();

        var result = await sender.Send(new AssignEmployeeCommand(currentUserId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/position/{newWarehousePositionId:guid}")]
    [HasPermission(WarehousePermissions.EmployeesUpdate)]
    public async Task<ActionResult<EmployeeResponse>> ChangeEmployeePosition(
        [FromRoute] Guid id,
        [FromRoute] Guid newWarehousePositionId,
        CancellationToken cancellationToken)
    {
        string? currentUserId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized();

        var result = await sender.Send(
            new ChangeEmployeePositionCommand(id, newWarehousePositionId, currentUserId),
            cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/suspend")]
    [HasPermission(WarehousePermissions.EmployeesUpdate)]
    public async Task<IActionResult> SuspendEmployee(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? currentUserId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized();

        var result = await sender.Send(new SuspendEmployeeCommand(id, currentUserId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/reactivate")]
    [HasPermission(WarehousePermissions.EmployeesUpdate)]
    public async Task<IActionResult> ReactivateEmployee(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? currentUserId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized();

        var result = await sender.Send(new ReactivateEmployeeCommand(id, currentUserId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/extend")]
    [HasPermission(WarehousePermissions.EmployeesUpdate)]
    public async Task<ActionResult<EmployeeResponse>> ExtendEmployeeAssignment(
        [FromRoute] Guid id,
        [FromQuery] DateTime newEndAt,
        CancellationToken cancellationToken)
    {
        string? currentUserId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized();

        var result = await sender.Send(
            new ExtendEmployeeAssignmentCommand(id, newEndAt, currentUserId),
            cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/end")]
    [HasPermission(WarehousePermissions.EmployeesUpdate)]
    public async Task<IActionResult> EndEmployeeAssignment(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        string? currentUserId = User.GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized();

        var result = await sender.Send(new EndEmployeeAssignmentCommand(id, currentUserId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(WarehousePermissions.EmployeesDelete)]
    public async Task<IActionResult> DeleteEmployee(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteEmployeeCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }
}
