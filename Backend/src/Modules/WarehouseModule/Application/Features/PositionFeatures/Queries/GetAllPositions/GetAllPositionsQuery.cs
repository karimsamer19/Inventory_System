using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetAllPositions;

public record GetAllPositionsQuery() : IRequest<Result<ICollection<PositionResponse>>>;
