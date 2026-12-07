using UserModule.Application.Common.Results.Enums;

namespace UserModule.Application.Common.Results.Helpers;

public class OpreationResult<T> : OpreationResult
{
    public T? Data { get; }

    private OpreationResult(EnOpreationResults status, IReadOnlyList<string> errors, T? data)
        : base(status, errors)
    {
        Data = data;
    }

    public static OpreationResult<T> Success(T data)
        => new(EnOpreationResults.Success, [], data);

    public new static OpreationResult<T> Failure(
        EnOpreationResults status,
        IEnumerable<string>? errors = null)
    {
        if (status == EnOpreationResults.Success)
            throw new ArgumentException("Invalid failure status.", nameof(status));

        return new OpreationResult<T>(status, [.. errors ?? []], default);
    }
}