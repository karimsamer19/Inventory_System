using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductCategory;

public record ChangeProductCategoryCommand(int ProductId, int CategoryId, string UpdatedById) : IRequest<Result>;
