using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Xarchive0.Core.ErrorResponse;
using Xarchive0.Core.Models;
using Xarchive0.Models;

namespace Xarchive0.Errors;

public sealed class GetHyperliquidL4OrderbookError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private GetHyperliquidL4OrderbookError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static GetHyperliquidL4OrderbookError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static GetHyperliquidL4OrderbookError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetHyperliquidL4OrderbookError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetHyperliquidL4OrderbookError)} holds no value.");
    }

    private static Task<GetHyperliquidL4OrderbookError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 429 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetHyperliquidL4OrderbookError> Response { get; } = new(Create);
}
