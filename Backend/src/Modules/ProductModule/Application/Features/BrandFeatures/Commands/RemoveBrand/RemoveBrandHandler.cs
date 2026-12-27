using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Commands.RemoveBrand;

public class RemoveBrandHandler(
    IBrandRepository brandRepository,
    IBrandCommandRepository brandCommandRepository,
    ICommitChanges commitChanges
) : IRequestHandler<RemoveBrandCommand, Result>
{
    public async ValueTask<Result> Handle(RemoveBrandCommand request, CancellationToken cancellationToken)
    {
        // Find Brand
        Brand? brand = await brandRepository.FindById(request.BrandId, cancellationToken);

        if (brand == null)
            return Result.NotFound($"Brand with id {request.BrandId} is not found");

        // Check is Brand is active
        if (brand.IsActive())
            return Result.Conflict($"Brand is Active", "You cannot remove active brand");

        // Remove from database
        brandCommandRepository.Remove(brand);

        // Save changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
