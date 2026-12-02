using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Xarchive0.Core.ErrorResponse;
using Xarchive0.Core.Models;
using Xarchive0.Models;

namespace Xarchive0.Errors;

public sealed class Web3VerifyError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<Web3ErrorResponse> _web3ErrorResponseValue;

    private Web3VerifyError(Optional<Error> errorValue,
        Optional<Web3ErrorResponse> web3ErrorResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
        _web3ErrorResponseValue = web3ErrorResponseValue;
    }

    private static Web3VerifyError AsError(Error value) => new(Optional<Error>.Some(value), default, default);

    private static Web3VerifyError AsWeb3ErrorResponse(Web3ErrorResponse value) =>
        new(default, Optional<Web3ErrorResponse>.Some(value), default);

    private static Web3VerifyError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetWeb3ErrorResponse([NotNullWhen(true)] out Web3ErrorResponse? value) =>
        _web3ErrorResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<Web3ErrorResponse, TResult> onWeb3ErrorResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetWeb3ErrorResponse(out var web3ErrorResponseValue) => onWeb3ErrorResponse(
                web3ErrorResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(Web3VerifyError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<Web3ErrorResponse> onWeb3ErrorResponse, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetWeb3ErrorResponse(out var web3ErrorResponseValue)) onWeb3ErrorResponse(web3ErrorResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(Web3VerifyError)} holds no value.");
    }

    private static Task<Web3VerifyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 429 => response.Json<Error>().As(AsError),
            403 => response.Json<Web3ErrorResponse>().As(AsWeb3ErrorResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<Web3VerifyError> Response { get; } = new(Create);
}
