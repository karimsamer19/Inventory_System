using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Commands.DeactivateBrand;

public class DeactivateBrandHandler(
    ICommitChanges commitChanges,
    IBrandRepository brandRepository
) : IRequestHandler<DeactivateBrandCommand, Result>
{
    public async ValueTask<Result> Handle(DeactivateBrandCommand request, CancellationToken cancellationToken)
    {
        // Find Brand
        Brand? brand = await brandRepository.FindById(request.BrandId, cancellationToken);

        if (brand == null)
            return Result.NotFound($"Brand with id {request.BrandId} is not found");

        // Check is Brand is active
        if (brand.IsInactive())
            return Result.Success();

        // Deactivate Brand
        brand.Deactivate(request.UpdatedBy);

        // Save changes 
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
