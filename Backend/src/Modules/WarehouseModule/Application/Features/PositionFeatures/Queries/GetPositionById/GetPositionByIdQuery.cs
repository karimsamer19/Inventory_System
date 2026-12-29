using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionById;

public record GetPositionByIdQuery(Guid Id) : IRequest<Result<PositionDetailsResponse>>;
