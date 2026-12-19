using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.BrandDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Queries.GetAllBrands;

public class GetAllBrandsHandler(IBrandRepository brandRepository) :
    IRequestHandler<GetAllBrandsQuery, Result<ICollection<BrandResponse>>>
{
    public async ValueTask<Result<ICollection<BrandResponse>>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
    {
        ICollection<Brand> brands = await brandRepository.BrandsAsync(cancellationToken);
        ICollection<BrandResponse> dtos = BrandMapper.ToBrandsResponse(brands);
        return Result.Success(dtos);
    }
}
