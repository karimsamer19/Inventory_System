using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductBrand;

public record ChangeProductBrandCommand(int ProductId, Guid? BrandId, string UpdatedById) : IRequest<Result>;
