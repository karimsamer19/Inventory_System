using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.BrandDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Queries.GetBrandById;

public class GetBrandByIdHandler(IBrandRepository brandRepository) :
    IRequestHandler<GetBrandByIdQuery, Result<BrandDetailsResponse>>
{
    public async ValueTask<Result<BrandDetailsResponse>> Handle(GetBrandByIdQuery request, CancellationToken cancellationToken)
    {
        Brand? brand = await brandRepository.FindById(request.Id, cancellationToken);

        if (brand == null)
            return Result.NotFound($"Brand with Name: {request.Id} is not exists.");

        BrandDetailsResponse dto = BrandMapper.ToBrandDetailsResponse(brand);
        return Result.Success(dto);
    }
}
