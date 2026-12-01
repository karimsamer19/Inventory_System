using System;
using System.Reflection.Metadata.Ecma335;
using UserModule.Application.Common.Results.Enums;

namespace UserModule.Application.Common.Results.Helpers;

public static class RepositoryResults
{
    public static EnRepositoryResults ReturnResult(int result)
    {
        return result switch
        {
            0 => EnRepositoryResults.Failed,
            _ => EnRepositoryResults.Success,
        };
    }
}
