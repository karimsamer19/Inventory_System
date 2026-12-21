using api.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Application.Features.ProductFeatures.Commands.ActivateProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.ArchiveProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductBarcode;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductBrand;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductCategory;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductSku;
using ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductUnitOfMeasurement;
using ProductModule.Application.Features.ProductFeatures.Commands.CreateProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.DeactivateProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.RemoveProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.RestoreProduct;
using ProductModule.Application.Features.ProductFeatures.Commands.UpdateProductInfo;
using ProductModule.Application.Features.ProductFeatures.Queries.GetAllProducts;
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductById;
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductByName;
using ProductModule.Application.Features.ProductFeatures.Queries.GetProductBySku;

namespace api.Controllers.Products;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionNames.Products.View)]
    public async Task<ActionResult<ICollection<ProductResponse>>> GetAllProducts(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllProductsQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = PermissionNames.Products.View)]
    public async Task<ActionResult<ProductDetailsResponse>> GetProductById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("name")]
    [Authorize(Policy = PermissionNames.Products.View)]
    public async Task<ActionResult<ProductDetailsResponse>> GetProductByName([FromQuery] string name, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductByNameQuery(name), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("sku")]
    [Authorize(Policy = PermissionNames.Products.View)]
    public async Task<ActionResult<ProductDetailsResponse>> GetProductBySku([FromQuery] string sku, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductBySkuQuery(sku), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionNames.Products.Create)]
    public async Task<ActionResult<ProductResponse>> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreateProductCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<ActionResult<ProductResponse>> UpdateProduct(
        [FromRoute] int id,
        [FromBody] UpdateProductInfoRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdateProductInfoCommand(id, userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/activate")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<IActionResult> ActivateProduct([FromRoute] int id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivateProductCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<IActionResult> DeactivateProduct([FromRoute] int id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivateProductCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/archive")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<IActionResult> ArchiveProduct([FromRoute] int id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ArchiveProductCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/restore")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<IActionResult> RestoreProduct([FromRoute] int id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new RestoreProductCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/barcode")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<ActionResult<ProductResponse>> ChangeProductBarcode(
        [FromRoute] int id,
        [FromQuery] string? barcode,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeProductBarcodeCommand(id, barcode, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/sku")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<ActionResult<ProductResponse>> ChangeProductSku(
        [FromRoute] int id,
        [FromQuery] string sku,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeProductSkuCommand(id, sku, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/brand")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<IActionResult> ChangeProductBrand(
        [FromRoute] int id,
        [FromQuery] Guid? brandId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeProductBrandCommand(id, brandId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/category/{categoryId:int}")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<IActionResult> ChangeProductCategory(
        [FromRoute] int id,
        [FromRoute] int categoryId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeProductCategoryCommand(id, categoryId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/unit-of-measurement/{unitOfMeasurementId:guid}")]
    [Authorize(Policy = PermissionNames.Products.Update)]
    public async Task<IActionResult> ChangeProductUnitOfMeasurement(
        [FromRoute] int id,
        [FromRoute] Guid unitOfMeasurementId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ChangeProductUnitOfMeasurementCommand(id, unitOfMeasurementId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PermissionNames.Products.Delete)]
    public async Task<IActionResult> RemoveProduct([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RemoveProductCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }
}