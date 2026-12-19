using System;
using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.DTOs.BrandDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Commands.UpdateBrandInfo;

public class UpdateBrandInfoHandler(
    ICommitChanges commitChanges,
    IBrandRepository brandRepository
) : IRequestHandler<UpdateBrandInfoCommand, Result<BrandResponse>>
{
    public async ValueTask<Result<BrandResponse>> Handle(UpdateBrandInfoCommand request, CancellationToken cancellationToken = default)
    {
        UpdateBrandInfoRequest dto = request.Dto;
        
        // Check Data
        Brand? brand = await brandRepository.FindById(request.BrandId, cancellationToken);

        if (brand == null)
            return Result.NotFound($"Brand with Id: {request.BrandId} is not found");

        // Update Info
        brand.UpdateDetails(dto.Name, dto.Description, dto.LogoUrl, request.UpdatedBy);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Generate Response Dto
        BrandResponse responseDto = BrandMapper.ToBrandResponse(brand);

        return Result.Success(responseDto);
    }
}
