using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Act.Core.ErrorResponse;
using Act.Core.Models;

namespace Act.Errors;

public sealed class CompaniesGetAssociatedCompaniesByContact87388C7AError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CompaniesGetAssociatedCompaniesByContact87388C7AError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CompaniesGetAssociatedCompaniesByContact87388C7AError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CompaniesGetAssociatedCompaniesByContact87388C7AError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(CompaniesGetAssociatedCompaniesByContact87388C7AError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(CompaniesGetAssociatedCompaniesByContact87388C7AError)} holds no value.");
    }

    private static Task<CompaniesGetAssociatedCompaniesByContact87388C7AError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 404 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CompaniesGetAssociatedCompaniesByContact87388C7AError> Response { get; } = new(
        Create);
}
