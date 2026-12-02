using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Xarchive0.Core.ErrorResponse;
using Xarchive0.Core.Models;
using Xarchive0.Models;

namespace Xarchive0.Errors;

public sealed class Web3SignupError : ApiError
{
    private readonly Optional<Web3ErrorResponse> _web3ErrorResponseValue;

    private Web3SignupError(Optional<Web3ErrorResponse> web3ErrorResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _web3ErrorResponseValue = web3ErrorResponseValue;
    }

    private static Web3SignupError AsWeb3ErrorResponse(Web3ErrorResponse value) =>
        new(Optional<Web3ErrorResponse>.Some(value), default);

    private static Web3SignupError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetWeb3ErrorResponse([NotNullWhen(true)] out Web3ErrorResponse? value) =>
        _web3ErrorResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Web3ErrorResponse, TResult> onWeb3ErrorResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetWeb3ErrorResponse(out var web3ErrorResponseValue) => onWeb3ErrorResponse(
                web3ErrorResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(Web3SignupError)} holds no value.")
        };

    public void Match(Action<Web3ErrorResponse> onWeb3ErrorResponse, Action<RawError> otherwise)
    {
        if (TryGetWeb3ErrorResponse(out var web3ErrorResponseValue)) onWeb3ErrorResponse(web3ErrorResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(Web3SignupError)} holds no value.");
    }

    private static Task<Web3SignupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            410 => response.Json<Web3ErrorResponse>().As(AsWeb3ErrorResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<Web3SignupError> Response { get; } = new(Create);
}
