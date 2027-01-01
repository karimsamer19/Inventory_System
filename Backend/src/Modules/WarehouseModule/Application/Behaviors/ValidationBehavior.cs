using System.Collections.Concurrent;
using System.Reflection;
using Ardalis.Result;
using FluentValidation;
using FluentValidation.Results;
using Mediator;

namespace WarehouseModule.Application.Behaviors;

public sealed class ValidationBehavior<TMessage, TResponse>(
    IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private static readonly ConcurrentDictionary<Type, Func<List<ValidationError>, object>> InvalidResultFactories = new();

    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next(message, cancellationToken);

        var context = new ValidationContext<TMessage>(message);

        ValidationResult[] validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        List<ValidationFailure> failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count == 0)
            return await next(message, cancellationToken);

        List<ValidationError> validationErrors = failures
            .Select(f => new ValidationError(
                identifier: f.PropertyName,
                errorMessage: f.ErrorMessage,
                errorCode: f.ErrorCode,
                severity: MapSeverity(f.Severity)))
            .ToList();

        return CreateInvalidResponse(validationErrors, failures);
    }

    private static TResponse CreateInvalidResponse(
        List<ValidationError> validationErrors,
        List<ValidationFailure> failures)
    {
        Type responseType = typeof(TResponse);

        if (responseType == typeof(Result))
            return (TResponse)(object)Result.Invalid(validationErrors);

        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            Func<List<ValidationError>, object> factory = InvalidResultFactories.GetOrAdd(
                responseType,
                static type =>
                {
                    MethodInfo invalidMethod = type.GetMethod(
                        nameof(Result<object>.Invalid),
                        BindingFlags.Public | BindingFlags.Static,
                        [typeof(List<ValidationError>)])
                        ?? throw new InvalidOperationException(
                            $"Could not find static Invalid(List<ValidationError>) method on {type.FullName}.");

                    return errors => invalidMethod.Invoke(null, [errors])!;
                });

            return (TResponse)factory(validationErrors);
        }

        throw new ValidationException(failures);
    }

    private static ValidationSeverity MapSeverity(Severity severity) => severity switch
    {
        Severity.Error => ValidationSeverity.Error,
        Severity.Warning => ValidationSeverity.Warning,
        Severity.Info => ValidationSeverity.Info,
        _ => ValidationSeverity.Error
    };
}
