using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Act.Core.ErrorResponse;
using Act.Core.Models;

namespace Act.Errors;

public sealed class UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error)} holds no value.");
    }

    private static Task<UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error> Response { get; } = new(
        Create);
}
