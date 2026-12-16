using System;
using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;
using ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.CreateUnit;

public record CreateUnitOfMeasurementCommand(Guid CreatedById, CreateUnitOfMeasurementRequestDTO Dto) : IRequest<Result<UnitOfMeasurementResponseDTO>>;
