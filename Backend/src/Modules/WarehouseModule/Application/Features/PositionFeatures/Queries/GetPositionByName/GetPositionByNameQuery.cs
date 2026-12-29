using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionByName;

public record GetPositionByNameQuery(string Name) : IRequest<Result<PositionDetailsResponse>>;
