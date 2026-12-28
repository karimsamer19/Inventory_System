namespace BuildingBlocks.Application.Authorization;

public interface IPermissionProvider
{
    IReadOnlyCollection<string> Permissions { get; }
}
