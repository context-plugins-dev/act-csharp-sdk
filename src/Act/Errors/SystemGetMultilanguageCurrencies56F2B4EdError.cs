using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Act.Core.ErrorResponse;
using Act.Core.Models;

namespace Act.Errors;

public sealed class SystemGetMultilanguageCurrencies56F2B4EdError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private SystemGetMultilanguageCurrencies56F2B4EdError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static SystemGetMultilanguageCurrencies56F2B4EdError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static SystemGetMultilanguageCurrencies56F2B4EdError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(SystemGetMultilanguageCurrencies56F2B4EdError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(SystemGetMultilanguageCurrencies56F2B4EdError)} holds no value.");
    }

    private static Task<SystemGetMultilanguageCurrencies56F2B4EdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SystemGetMultilanguageCurrencies56F2B4EdError> Response { get; } = new(Create);
}
