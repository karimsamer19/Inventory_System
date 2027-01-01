using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByName;

public record GetLocationByNameQuery(string Name) : IRequest<Result<LocationDetailsResponse>>;
