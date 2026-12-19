using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.BrandDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Queries.GetBrandByName;

public class GetBrandByNameHandler(
    IBrandRepository brandRepository
) : IRequestHandler<GetBrandByNameQuery, Result<BrandDetailsResponse>>
{
    public async ValueTask<Result<BrandDetailsResponse>> Handle(GetBrandByNameQuery request, CancellationToken cancellationToken)
    {
        Brand? brand = await brandRepository.FindByName(request.Name, cancellationToken);

        if (brand == null)
            return Result.NotFound($"Brand with Name: {request.Name} is not exists.");
        
        BrandDetailsResponse dto = BrandMapper.ToBrandDetailsResponse(brand);
        return Result.Success(dto);
    }
}
