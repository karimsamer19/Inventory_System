using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.CategoryDTOs.Requests;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.CreateCategory;

public record CreateCategoryCommand(Guid CreatedById, CreateCategoryRequest Dto) : IRequest<Result<CategoryResponse>>;
