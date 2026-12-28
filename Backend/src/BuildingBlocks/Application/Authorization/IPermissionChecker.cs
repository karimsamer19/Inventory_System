namespace BuildingBlocks.Application.Authorization;

public interface IPermissionChecker
{
    Task<bool> HasPermissionAsync(
        string userId,
        string permission,
        CancellationToken cancellationToken = default);
}
