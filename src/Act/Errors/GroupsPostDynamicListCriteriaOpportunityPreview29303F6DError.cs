using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Act.Core.ErrorResponse;
using Act.Core.Models;

namespace Act.Errors;

public sealed class GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError)} holds no value.");
    }

    private static Task<GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError> Response { get; } = new(
        Create);
}
