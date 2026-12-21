using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveProductToUnit;

public record RemoveProductToUnitCommand(
    int ProductId,
    Guid UnitId,
    string UpdatedBy
) : IRequest<Result>;