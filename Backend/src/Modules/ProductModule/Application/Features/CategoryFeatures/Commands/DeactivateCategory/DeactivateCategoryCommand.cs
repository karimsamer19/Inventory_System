using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.DeactivateCategory;

public record DeactivateCategoryCommand(int CategoryId, string UpdatedById) : IRequest<Result>;
