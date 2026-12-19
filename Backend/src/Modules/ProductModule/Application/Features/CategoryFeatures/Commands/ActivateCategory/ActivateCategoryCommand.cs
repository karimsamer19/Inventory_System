using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.ActivateCategory;

public record ActivateCategoryCommand(int CategoryId, Guid UpdatedById) : IRequest<Result>;
