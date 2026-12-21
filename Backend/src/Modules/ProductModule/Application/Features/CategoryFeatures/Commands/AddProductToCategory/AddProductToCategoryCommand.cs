using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.AddProductToCategory;

public record AddProductToCategoryCommand(
    int ProductId,
    int CategoryId,
    string UpdatedBy
) : IRequest<Result>;
