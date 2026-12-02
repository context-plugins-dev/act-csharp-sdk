using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Act.Core.ErrorResponse;
using Act.Core.Models;

namespace Act.Errors;

public sealed class OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError)} holds no value.");
    }

    private static Task<OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 404 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError> Response { get; } = new(
        Create);
}
