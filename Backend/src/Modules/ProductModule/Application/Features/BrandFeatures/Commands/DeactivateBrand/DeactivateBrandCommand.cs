using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.DeactivateBrand;

public record DeactivateBrandCommand(Guid BrandId, Guid UpdatedBy) : IRequest<Result>;
