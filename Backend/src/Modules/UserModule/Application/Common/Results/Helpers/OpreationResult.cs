using UserModule.Application.Common.Results.Enums;

namespace UserModule.Application.Common.Results.Helpers;

public class OpreationResult
{
    public EnOpreationResults Status { get; }
    public IReadOnlyList<string> Errors { get; }

    public bool Succeeded => Status == EnOpreationResults.Success;

    private OpreationResult(EnOpreationResults status, IReadOnlyList<string> errors)
    {
        Status = status;
        Errors = errors;
    }

    public static OpreationResult Success()
        => new(EnOpreationResults.Success, []);

    public static OpreationResult Failure(
        EnOpreationResults status,
        IEnumerable<string>? errors = null)
    {
        if (status == EnOpreationResults.Success)
            throw new ArgumentException("Invalid failure status.", nameof(status));

        return new OpreationResult(status, [.. errors ?? []]);
    }

    public static OpreationResult ReturnResult(int result)
    {
        return result switch
        {
            0 => Failure(EnOpreationResults.Failed),
            > 0 => Success(),
            _ => throw new ArgumentOutOfRangeException(nameof(result))
        };
    }
    

}