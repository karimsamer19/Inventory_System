using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.ActivateBrand;

public record ActivateBrandCommand(Guid BrandId, string UpdatedBy) : IRequest<Result>;
