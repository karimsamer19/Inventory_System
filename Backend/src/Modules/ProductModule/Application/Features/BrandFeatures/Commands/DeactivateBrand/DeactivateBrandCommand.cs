using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.DeactivateBrand;

public record DeactivateBrandCommand(Guid BrandId, string UpdatedBy) : IRequest<Result>;
