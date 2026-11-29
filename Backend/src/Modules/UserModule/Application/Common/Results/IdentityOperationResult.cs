using System;

namespace UserModule.Application.Common.Results;

public class IdentityOperationResult
{
    public bool Succeeded { get; }
    public IReadOnlyList<string> Errors { get; }

    private IdentityOperationResult(bool succeeded, IReadOnlyList<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors;
    }
    public static IdentityOperationResult Success()
    {
        return new IdentityOperationResult(true, Array.Empty<string>());
    }

    public static IdentityOperationResult Failure(IEnumerable<string> errors)
    {
        return new IdentityOperationResult(false, errors.ToList());
    }

}
