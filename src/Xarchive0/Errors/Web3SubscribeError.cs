using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Xarchive0.Core.ErrorResponse;
using Xarchive0.Core.Models;
using Xarchive0.Models;

namespace Xarchive0.Errors;

public sealed class Web3SubscribeError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<V1Web3Subscribe402ErrorWeb3Subscribe> _v1Web3Subscribe402ErrorWeb3SubscribeValue;

    private readonly Optional<Web3ErrorResponse> _web3ErrorResponseValue;

    private Web3SubscribeError(Optional<Error> errorValue,
        Optional<V1Web3Subscribe402ErrorWeb3Subscribe> v1Web3Subscribe402ErrorWeb3SubscribeValue,
        Optional<Web3ErrorResponse> web3ErrorResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
        _v1Web3Subscribe402ErrorWeb3SubscribeValue = v1Web3Subscribe402ErrorWeb3SubscribeValue;
        _web3ErrorResponseValue = web3ErrorResponseValue;
    }

    private static Web3SubscribeError AsError(Error value) =>
        new(Optional<Error>.Some(value), default, default, default);

    private static Web3SubscribeError AsV1Web3Subscribe402ErrorWeb3Subscribe(V1Web3Subscribe402ErrorWeb3Subscribe value) =>
        new(default, Optional<V1Web3Subscribe402ErrorWeb3Subscribe>.Some(value), default, default);

    private static Web3SubscribeError AsWeb3ErrorResponse(Web3ErrorResponse value) =>
        new(default, default, Optional<Web3ErrorResponse>.Some(value), default);

    private static Web3SubscribeError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetV1Web3Subscribe402ErrorWeb3Subscribe([NotNullWhen(true)] out V1Web3Subscribe402ErrorWeb3Subscribe? value) =>
        _v1Web3Subscribe402ErrorWeb3SubscribeValue.TryGetValue(out value);

    public bool TryGetWeb3ErrorResponse([NotNullWhen(true)] out Web3ErrorResponse? value) =>
        _web3ErrorResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<V1Web3Subscribe402ErrorWeb3Subscribe, TResult> onV1Web3Subscribe402ErrorWeb3Subscribe,
        Func<Web3ErrorResponse, TResult> onWeb3ErrorResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetV1Web3Subscribe402ErrorWeb3Subscribe(
                out var v1Web3Subscribe402ErrorWeb3SubscribeValue) => onV1Web3Subscribe402ErrorWeb3Subscribe(
                v1Web3Subscribe402ErrorWeb3SubscribeValue),
            _ when TryGetWeb3ErrorResponse(out var web3ErrorResponseValue) => onWeb3ErrorResponse(
                web3ErrorResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(Web3SubscribeError)} holds no value.")
        };

    public void Match(Action<Error> onError,
        Action<V1Web3Subscribe402ErrorWeb3Subscribe> onV1Web3Subscribe402ErrorWeb3Subscribe,
        Action<Web3ErrorResponse> onWeb3ErrorResponse,
        Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetV1Web3Subscribe402ErrorWeb3Subscribe(
            out var v1Web3Subscribe402ErrorWeb3SubscribeValue)) onV1Web3Subscribe402ErrorWeb3Subscribe(
            v1Web3Subscribe402ErrorWeb3SubscribeValue);
        else if (TryGetWeb3ErrorResponse(out var web3ErrorResponseValue)) onWeb3ErrorResponse(web3ErrorResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(Web3SubscribeError)} holds no value.");
    }

    private static Task<Web3SubscribeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<V1Web3Subscribe402ErrorWeb3Subscribe>().As(AsV1Web3Subscribe402ErrorWeb3Subscribe),
            403 => response.Json<Web3ErrorResponse>().As(AsWeb3ErrorResponse),
            429 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<Web3SubscribeError> Response { get; } = new(Create);
}
