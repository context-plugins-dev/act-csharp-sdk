using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Act.Core.ErrorResponse;
using Act.Core.Models;

namespace Act.Errors;

public sealed class OpportunitiesPatchOpportunityProduct647E55BbError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private OpportunitiesPatchOpportunityProduct647E55BbError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static OpportunitiesPatchOpportunityProduct647E55BbError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static OpportunitiesPatchOpportunityProduct647E55BbError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(OpportunitiesPatchOpportunityProduct647E55BbError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(OpportunitiesPatchOpportunityProduct647E55BbError)} holds no value.");
    }

    private static Task<OpportunitiesPatchOpportunityProduct647E55BbError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 404 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<OpportunitiesPatchOpportunityProduct647E55BbError> Response { get; } = new(Create);
}
