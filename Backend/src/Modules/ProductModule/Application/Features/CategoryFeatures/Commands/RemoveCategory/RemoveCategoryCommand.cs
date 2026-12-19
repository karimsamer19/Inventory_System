using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.RemoveCategory;

public record RemoveCategoryCommand(int CategoryId) : IRequest<Result>;
