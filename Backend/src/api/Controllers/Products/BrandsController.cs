using api.Authorization;
using ProductModule.Application.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.DTOs.BrandDTOs.Responses;
using ProductModule.Application.Features.BrandFeatures.Commands.ActivateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.AddProductToBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.CreateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.DeactivateBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.RemoveBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.RemoveProductToBrand;
using ProductModule.Application.Features.BrandFeatures.Commands.UpdateBrandInfo;
using ProductModule.Application.Features.BrandFeatures.Queries.GetAllBrands;
using ProductModule.Application.Features.BrandFeatures.Queries.GetBrandById;
using ProductModule.Application.Features.BrandFeatures.Queries.GetBrandByName;

namespace api.Controllers.Products;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BrandsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(ProductPermissions.BrandsView)]
    public async Task<ActionResult<ICollection<BrandResponse>>> GetAllBrands(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllBrandsQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(ProductPermissions.BrandsView)]
    public async Task<ActionResult<BrandDetailsResponse>> GetBrandById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetBrandByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("name")]
    [HasPermission(ProductPermissions.BrandsView)]
    public async Task<ActionResult<BrandDetailsResponse>> GetBrandByName([FromQuery] string name, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetBrandByNameQuery(name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(ProductPermissions.BrandsCreate)]
    public async Task<ActionResult<BrandResponse>> CreateBrand(
        [FromBody] CreateBrandRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreateBrandCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}")]
    [HasPermission(ProductPermissions.BrandsUpdate)]

    public async Task<ActionResult<BrandResponse>> UpdateBrand(
        [FromRoute] Guid id,
        [FromBody] UpdateBrandInfoRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdateBrandInfoCommand(userId, id, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [HasPermission(ProductPermissions.BrandsUpdate)]
    public async Task<IActionResult> ActivateBrand([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivateBrandCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [HasPermission(ProductPermissions.BrandsUpdate)]
    public async Task<IActionResult> DeactivateBrand([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivateBrandCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(ProductPermissions.BrandsDelete)]
    public async Task<IActionResult> RemoveBrand([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RemoveBrandCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{brandId:guid}/products/{productId:int}")]
    [HasPermission(ProductPermissions.BrandsManageProducts)]
    public async Task<IActionResult> AddProductToBrand(
        [FromRoute] Guid brandId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new AddProductToBrandCommand(productId, brandId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{brandId:guid}/products/{productId:int}")]
    [HasPermission(ProductPermissions.BrandsManageProducts)]
    public async Task<IActionResult> RemoveProductFromBrand(
        [FromRoute] Guid brandId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new RemoveProductToBrandCommand(productId, brandId, userId), cancellationToken);
        return this.ToActionResult(result);
    }
}
