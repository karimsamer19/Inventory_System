using api.Authorization;
using ProductModule.Application.Authorization;
using api.Extensions;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductModule.Application.DTOs.CategoryDTOs.Requests;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Application.Features.CategoryFeatures.Commands.ActivateCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.AddProductToCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.CreateCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.DeactivateCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.RemoveCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.RemoveProductToCategory;
using ProductModule.Application.Features.CategoryFeatures.Commands.UpdateCategoryInfo;
using ProductModule.Application.Features.CategoryFeatures.Queries.GetAllCategories;
using ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryById;
using ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryByTitle;

namespace api.Controllers.Products;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(ProductPermissions.CategoriesView)]
    public async Task<ActionResult<ICollection<CategoryResponse>>> GetAllCategories(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllCategoriesQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:int}")]
    [HasPermission(ProductPermissions.CategoriesView)]
    public async Task<ActionResult<CategoryDetailsResponse>> GetCategoryById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("title")]
    [HasPermission(ProductPermissions.CategoriesView)]
    public async Task<ActionResult<CategoryDetailsResponse>> GetCategoryByTitle([FromQuery] string title, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCategoryByTitleQuery(title), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(ProductPermissions.CategoriesCreate)]
    public async Task<ActionResult<CategoryResponse>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new CreateCategoryCommand(userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}")]
    [HasPermission(ProductPermissions.CategoriesUpdate)]
    public async Task<ActionResult<CategoryResponse>> UpdateCategory(
        [FromRoute] int id,
        [FromBody] UpdateCategoryInfoRequest request,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new UpdateCategoryInfoCommand(id, userId, request), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/activate")]
    [HasPermission(ProductPermissions.CategoriesUpdate)]
    public async Task<IActionResult> ActivateCategory([FromRoute] int id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new ActivateCategoryCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/deactivate")]
    [HasPermission(ProductPermissions.CategoriesUpdate)]
    public async Task<IActionResult> DeactivateCategory([FromRoute] int id, CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new DeactivateCategoryCommand(id, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    [HasPermission(ProductPermissions.CategoriesDelete)]
    public async Task<IActionResult> RemoveCategory([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RemoveCategoryCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{categoryId:int}/products/{productId:int}")]
    [HasPermission(ProductPermissions.CategoriesManageProducts)]
    public async Task<IActionResult> AddProductToCategory(
        [FromRoute] int categoryId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new AddProductToCategoryCommand(productId, categoryId, userId), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{categoryId:int}/products/{productId:int}")]
    [HasPermission(ProductPermissions.CategoriesManageProducts)]
    public async Task<IActionResult> RemoveProductFromCategory(
        [FromRoute] int categoryId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        string? userId = User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await sender.Send(new RemoveProductToCategoryCommand(productId, categoryId, userId), cancellationToken);
        return this.ToActionResult(result);
    }
}
