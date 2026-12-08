using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Xarchive0.Core.ErrorResponse;
using Xarchive0.Core.Models;
using Xarchive0.Models;

namespace Xarchive0.Errors;

public sealed class Web3SubscribeError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<V1Web3Subscribe402ErrorWeb3Subscribe> _v1Web3Subscribe402ErrorWeb3SubscribeValue;

    private Web3SubscribeError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<V1Web3Subscribe402ErrorWeb3Subscribe> v1Web3Subscribe402ErrorWeb3SubscribeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _v1Web3Subscribe402ErrorWeb3SubscribeValue = v1Web3Subscribe402ErrorWeb3SubscribeValue;
    }

    private static Web3SubscribeError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default);

    private static Web3SubscribeError AsV1Web3Subscribe402ErrorWeb3Subscribe(V1Web3Subscribe402ErrorWeb3Subscribe value) =>
        new(default, Optional<V1Web3Subscribe402ErrorWeb3Subscribe>.Some(value), default);

    private static Web3SubscribeError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetV1Web3Subscribe402ErrorWeb3Subscribe([NotNullWhen(true)] out V1Web3Subscribe402ErrorWeb3Subscribe? value) =>
        _v1Web3Subscribe402ErrorWeb3SubscribeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<V1Web3Subscribe402ErrorWeb3Subscribe, TResult> onV1Web3Subscribe402ErrorWeb3Subscribe,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetV1Web3Subscribe402ErrorWeb3Subscribe(
                out var v1Web3Subscribe402ErrorWeb3SubscribeValue) => onV1Web3Subscribe402ErrorWeb3Subscribe(
                v1Web3Subscribe402ErrorWeb3SubscribeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(Web3SubscribeError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<V1Web3Subscribe402ErrorWeb3Subscribe> onV1Web3Subscribe402ErrorWeb3Subscribe,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetV1Web3Subscribe402ErrorWeb3Subscribe(
            out var v1Web3Subscribe402ErrorWeb3SubscribeValue)) onV1Web3Subscribe402ErrorWeb3Subscribe(
            v1Web3Subscribe402ErrorWeb3SubscribeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(Web3SubscribeError)} holds no value.");
    }

    private static Task<Web3SubscribeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<V1Web3Subscribe402ErrorWeb3Subscribe>().As(AsV1Web3Subscribe402ErrorWeb3Subscribe),
            403 or 429 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<Web3SubscribeError> Response { get; } = new(Create);
}
