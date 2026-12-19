using System;
using Ardalis.Result;
using Mediator;
using Microsoft.AspNetCore.Identity;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.DTOs.BrandDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Commands.CreateBrand;

public class CreateBrandHandler(
    ICommitChanges commitChanges,
    IBrandCommandRepository brandCommandRepository
) : IRequestHandler<CreateBrandCommand, Result<BrandResponse>>
{
    public async ValueTask<Result<BrandResponse>> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        CreateBrandRequest dto = request.Dto;

        // Create Brand
        Brand brand = BrandMapper.ToBrand(request.CreatedBy, dto);
        
        // Add To Database
        await brandCommandRepository.AddAsync(brand, cancellationToken);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Create response dto
        BrandResponse brandResponse = BrandMapper.ToBrandResponse(brand);
        
        // Return Result
        return Result.Success(brandResponse);
    }
}
