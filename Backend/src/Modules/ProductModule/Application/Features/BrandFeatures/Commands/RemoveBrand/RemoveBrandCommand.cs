using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.RemoveBrand;

public record RemoveBrandCommand(Guid BrandId) : IRequest<Result>;
