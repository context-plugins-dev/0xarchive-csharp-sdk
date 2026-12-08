using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Stable, machine-readable error code. Branch on this value, not on the <c>error</c> text.
/// <para>
/// <b>Contract codes</b>
/// </para>
/// <para>
/// | Code | HTTP | Meaning |
/// |---|---|---|
/// | <c>invalid_parameter</c> | 400 | A parameter failed to parse or validate. <c>param</c> names it and <c>valid_values</c> lists accepted values where the set is fixed. |
/// | <c>invalid_symbol</c> | 400 | The symbol is not listed on this venue. |
/// | <c>invalid_interval</c> | 400 | The <c>interval</c> (bucket width) is not one this route accepts. |
/// | <c>invalid_cursor</c> | 400 | The <c>cursor</c> is malformed, stale, or was issued for other filters. Restart pagination without a cursor. Trades, liquidations, L2 and L4 diffs, order history and TP/SL routes currently return the first page for a malformed cursor instead. |
/// | <c>invalid_time_range</c> | 400 | <c>start</c> is after <c>end</c>, a time value could not be parsed, or an order-book <c>timestamp</c> is outside the supported range. |
/// | <c>range_before_coverage</c> | 400 | The whole requested range ends before the first instant this dataset is served from. |
/// | <c>historical_range_exceeded</c> | 403 | The requested span is longer than the plan allows in one request or replay. |
/// | <c>historical_depth_exceeded</c> | 403 | The request reaches further back than the plan's history window. |
/// | <c>unsupported_for_venue</c> | 404 | The venue does not offer this datatype. The message, <c>datatype</c> and <c>available_on</c> name where it is served. |
/// | <c>route_not_found</c> | 404 | No route matches the path or method. <c>GET /v1/capabilities</c> lists the routes each venue serves. |
/// | <c>not_found</c> | 404 | The route exists but the requested resource (for example an incident, endpoint or outcome id) does not. |
/// | <c>unauthorized</c> | 401 | The API key is missing or invalid. |
/// | <c>forbidden</c> | 403 | The key is valid but not allowed to make this request, including a dataset its plan does not include: <c>datatype</c>, <c>required_plans</c> and <c>upgrade_url</c> name it. A refused request is not charged. |
/// | <c>insufficient_credits</c> | 429 | The monthly credit allowance is spent (402 on pay-per-request routes). |
/// | <c>rate_limited</c> | 429 | Too many requests or concurrent queries. Retry after the interval in the rate-limit headers. |
/// | <c>conflict</c> | 409 | The request conflicts with the current state of the resource. |
/// | <c>upstream_unavailable</c> | 503 | A dependency is unavailable or saturated. Retry shortly; the response carries <c>Retry-After</c>. |
/// | <c>internal_error</c> | 500 | An unexpected server error. Quote <c>request_id</c> when contacting support. |
/// </para>
/// <para>
/// <b>WebSocket only</b> (sent in <c>{"type":"error"}</c> messages, never by REST)
/// </para>
/// <para>
/// | Code | Where | Meaning |
/// |---|---|---|
/// | <c>endpoint_unsupported</c> | WebSocket | This WebSocket endpoint does not serve the channel or operation. The message names the endpoint that does. |
/// | <c>slow_consumer</c> | WebSocket | The connection fell behind a stream and messages were dropped. Re-subscribe, or restart the replay, to resynchronise. |
/// </para>
/// <para>
/// <b>Route-specific codes</b>
/// </para>
/// <para>
/// | Code | HTTP | Meaning |
/// |---|---|---|
/// | <c>positions_unavailable</c> | 503 | Account positions are temporarily unavailable for this venue. |
/// | <c>reconstruction_unavailable</c> | 503 | The as-of positions state for this instant cannot be reconstructed right now. |
/// | <c>snapshot_advanced</c> | 409 | A positions market cursor pinned a snapshot that has since been replaced or expired. Restart pagination. |
/// | <c>pagination_unavailable</c> | 503 | The next positions page cannot be served right now. Retry the same cursor shortly. |
/// | <c>api_key_limit_reached</c> | 403 | The account already holds the maximum number of API keys for its plan. |
/// | <c>wallet_requires_plan</c> | 402 | A wallet-authenticated key needs an active plan for this request. |
/// | <c>wallet_account_required</c> | 403 | Wallet sign-in needs an existing account linked to the wallet. |
/// | <c>wallet_free_signup_retired</c> | 410 | Free wallet sign-up is no longer offered. |
/// | <c>account_disabled</c> | 403 | The account is disabled. |
/// | <c>oauth_not_permitted</c> | 403 | This route is not available to OAuth access tokens. |
/// | <c>insufficient_scope</c> | 403 | The OAuth access token lacks the scope this route requires. |
/// </para>
/// <para>
/// <b>Legacy names.</b> Requests without <c>0xArchive-Version: 2026-10-01</c> keep the four names that predate the contract; with the header they receive the contract names instead.
/// </para>
/// <para>
/// | Code | HTTP | Meaning |
/// |---|---|---|
/// | <c>invalid_query_params</c> | 400 | Legacy name of <c>invalid_parameter</c> (query parameter), or of <c>invalid_cursor</c> when the parameter is <c>cursor</c>, sent without the version header. |
/// | <c>invalid_path_params</c> | 400 | Legacy name of <c>invalid_parameter</c> (path parameter), sent without the version header. |
/// | <c>history_window_exceeded</c> | 403 | Legacy name of <c>historical_depth_exceeded</c>, sent without the version header. |
/// | <c>request_range_exceeded</c> | 403 | Legacy name of <c>historical_range_exceeded</c>, sent without the version header. |
/// </para>
/// <para>
/// Treat any value not listed here as a generic error of the HTTP status.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode InvalidParameter = new("invalid_parameter");

    public static readonly ErrorCode InvalidSymbol = new("invalid_symbol");

    public static readonly ErrorCode InvalidInterval = new("invalid_interval");

    public static readonly ErrorCode InvalidCursor = new("invalid_cursor");

    public static readonly ErrorCode InvalidTimeRange = new("invalid_time_range");

    public static readonly ErrorCode RangeBeforeCoverage = new("range_before_coverage");

    public static readonly ErrorCode HistoricalRangeExceeded = new("historical_range_exceeded");

    public static readonly ErrorCode HistoricalDepthExceeded = new("historical_depth_exceeded");

    public static readonly ErrorCode UnsupportedForVenue = new("unsupported_for_venue");

    public static readonly ErrorCode RouteNotFound = new("route_not_found");

    public static readonly ErrorCode NotFound = new("not_found");

    public static readonly ErrorCode Unauthorized = new("unauthorized");

    public static readonly ErrorCode Forbidden = new("forbidden");

    public static readonly ErrorCode InsufficientCredits = new("insufficient_credits");

    public static readonly ErrorCode RateLimited = new("rate_limited");

    public static readonly ErrorCode Conflict = new("conflict");

    public static readonly ErrorCode UpstreamUnavailable = new("upstream_unavailable");

    public static readonly ErrorCode InternalError = new("internal_error");

    public static readonly ErrorCode EndpointUnsupported = new("endpoint_unsupported");

    public static readonly ErrorCode SlowConsumer = new("slow_consumer");

    public static readonly ErrorCode PositionsUnavailable = new("positions_unavailable");

    public static readonly ErrorCode ReconstructionUnavailable = new("reconstruction_unavailable");

    public static readonly ErrorCode SnapshotAdvanced = new("snapshot_advanced");

    public static readonly ErrorCode PaginationUnavailable = new("pagination_unavailable");

    public static readonly ErrorCode ApiKeyLimitReached = new("api_key_limit_reached");

    public static readonly ErrorCode WalletRequiresPlan = new("wallet_requires_plan");

    public static readonly ErrorCode WalletAccountRequired = new("wallet_account_required");

    public static readonly ErrorCode WalletFreeSignupRetired = new("wallet_free_signup_retired");

    public static readonly ErrorCode AccountDisabled = new("account_disabled");

    public static readonly ErrorCode OauthNotPermitted = new("oauth_not_permitted");

    public static readonly ErrorCode InsufficientScope = new("insufficient_scope");

    public static readonly ErrorCode InvalidQueryParams = new("invalid_query_params");

    public static readonly ErrorCode InvalidPathParams = new("invalid_path_params");

    public static readonly ErrorCode HistoryWindowExceeded = new("history_window_exceeded");

    public static readonly ErrorCode RequestRangeExceeded = new("request_range_exceeded");

    public TResult Match<TResult>(Func<TResult> onInvalidParameter,
        Func<TResult> onInvalidSymbol,
        Func<TResult> onInvalidInterval,
        Func<TResult> onInvalidCursor,
        Func<TResult> onInvalidTimeRange,
        Func<TResult> onRangeBeforeCoverage,
        Func<TResult> onHistoricalRangeExceeded,
        Func<TResult> onHistoricalDepthExceeded,
        Func<TResult> onUnsupportedForVenue,
        Func<TResult> onRouteNotFound,
        Func<TResult> onNotFound,
        Func<TResult> onUnauthorized,
        Func<TResult> onForbidden,
        Func<TResult> onInsufficientCredits,
        Func<TResult> onRateLimited,
        Func<TResult> onConflict,
        Func<TResult> onUpstreamUnavailable,
        Func<TResult> onInternalError,
        Func<TResult> onEndpointUnsupported,
        Func<TResult> onSlowConsumer,
        Func<TResult> onPositionsUnavailable,
        Func<TResult> onReconstructionUnavailable,
        Func<TResult> onSnapshotAdvanced,
        Func<TResult> onPaginationUnavailable,
        Func<TResult> onApiKeyLimitReached,
        Func<TResult> onWalletRequiresPlan,
        Func<TResult> onWalletAccountRequired,
        Func<TResult> onWalletFreeSignupRetired,
        Func<TResult> onAccountDisabled,
        Func<TResult> onOauthNotPermitted,
        Func<TResult> onInsufficientScope,
        Func<TResult> onInvalidQueryParams,
        Func<TResult> onInvalidPathParams,
        Func<TResult> onHistoryWindowExceeded,
        Func<TResult> onRequestRangeExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidParameter => onInvalidParameter(),
            _ when this == InvalidSymbol => onInvalidSymbol(),
            _ when this == InvalidInterval => onInvalidInterval(),
            _ when this == InvalidCursor => onInvalidCursor(),
            _ when this == InvalidTimeRange => onInvalidTimeRange(),
            _ when this == RangeBeforeCoverage => onRangeBeforeCoverage(),
            _ when this == HistoricalRangeExceeded => onHistoricalRangeExceeded(),
            _ when this == HistoricalDepthExceeded => onHistoricalDepthExceeded(),
            _ when this == UnsupportedForVenue => onUnsupportedForVenue(),
            _ when this == RouteNotFound => onRouteNotFound(),
            _ when this == NotFound => onNotFound(),
            _ when this == Unauthorized => onUnauthorized(),
            _ when this == Forbidden => onForbidden(),
            _ when this == InsufficientCredits => onInsufficientCredits(),
            _ when this == RateLimited => onRateLimited(),
            _ when this == Conflict => onConflict(),
            _ when this == UpstreamUnavailable => onUpstreamUnavailable(),
            _ when this == InternalError => onInternalError(),
            _ when this == EndpointUnsupported => onEndpointUnsupported(),
            _ when this == SlowConsumer => onSlowConsumer(),
            _ when this == PositionsUnavailable => onPositionsUnavailable(),
            _ when this == ReconstructionUnavailable => onReconstructionUnavailable(),
            _ when this == SnapshotAdvanced => onSnapshotAdvanced(),
            _ when this == PaginationUnavailable => onPaginationUnavailable(),
            _ when this == ApiKeyLimitReached => onApiKeyLimitReached(),
            _ when this == WalletRequiresPlan => onWalletRequiresPlan(),
            _ when this == WalletAccountRequired => onWalletAccountRequired(),
            _ when this == WalletFreeSignupRetired => onWalletFreeSignupRetired(),
            _ when this == AccountDisabled => onAccountDisabled(),
            _ when this == OauthNotPermitted => onOauthNotPermitted(),
            _ when this == InsufficientScope => onInsufficientScope(),
            _ when this == InvalidQueryParams => onInvalidQueryParams(),
            _ when this == InvalidPathParams => onInvalidPathParams(),
            _ when this == HistoryWindowExceeded => onHistoryWindowExceeded(),
            _ when this == RequestRangeExceeded => onRequestRangeExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidParameter,
        Action onInvalidSymbol,
        Action onInvalidInterval,
        Action onInvalidCursor,
        Action onInvalidTimeRange,
        Action onRangeBeforeCoverage,
        Action onHistoricalRangeExceeded,
        Action onHistoricalDepthExceeded,
        Action onUnsupportedForVenue,
        Action onRouteNotFound,
        Action onNotFound,
        Action onUnauthorized,
        Action onForbidden,
        Action onInsufficientCredits,
        Action onRateLimited,
        Action onConflict,
        Action onUpstreamUnavailable,
        Action onInternalError,
        Action onEndpointUnsupported,
        Action onSlowConsumer,
        Action onPositionsUnavailable,
        Action onReconstructionUnavailable,
        Action onSnapshotAdvanced,
        Action onPaginationUnavailable,
        Action onApiKeyLimitReached,
        Action onWalletRequiresPlan,
        Action onWalletAccountRequired,
        Action onWalletFreeSignupRetired,
        Action onAccountDisabled,
        Action onOauthNotPermitted,
        Action onInsufficientScope,
        Action onInvalidQueryParams,
        Action onInvalidPathParams,
        Action onHistoryWindowExceeded,
        Action onRequestRangeExceeded,
        Action<string> otherwise)
    {
        if (this == InvalidParameter) onInvalidParameter();
        else if (this == InvalidSymbol) onInvalidSymbol();
        else if (this == InvalidInterval) onInvalidInterval();
        else if (this == InvalidCursor) onInvalidCursor();
        else if (this == InvalidTimeRange) onInvalidTimeRange();
        else if (this == RangeBeforeCoverage) onRangeBeforeCoverage();
        else if (this == HistoricalRangeExceeded) onHistoricalRangeExceeded();
        else if (this == HistoricalDepthExceeded) onHistoricalDepthExceeded();
        else if (this == UnsupportedForVenue) onUnsupportedForVenue();
        else if (this == RouteNotFound) onRouteNotFound();
        else if (this == NotFound) onNotFound();
        else if (this == Unauthorized) onUnauthorized();
        else if (this == Forbidden) onForbidden();
        else if (this == InsufficientCredits) onInsufficientCredits();
        else if (this == RateLimited) onRateLimited();
        else if (this == Conflict) onConflict();
        else if (this == UpstreamUnavailable) onUpstreamUnavailable();
        else if (this == InternalError) onInternalError();
        else if (this == EndpointUnsupported) onEndpointUnsupported();
        else if (this == SlowConsumer) onSlowConsumer();
        else if (this == PositionsUnavailable) onPositionsUnavailable();
        else if (this == ReconstructionUnavailable) onReconstructionUnavailable();
        else if (this == SnapshotAdvanced) onSnapshotAdvanced();
        else if (this == PaginationUnavailable) onPaginationUnavailable();
        else if (this == ApiKeyLimitReached) onApiKeyLimitReached();
        else if (this == WalletRequiresPlan) onWalletRequiresPlan();
        else if (this == WalletAccountRequired) onWalletAccountRequired();
        else if (this == WalletFreeSignupRetired) onWalletFreeSignupRetired();
        else if (this == AccountDisabled) onAccountDisabled();
        else if (this == OauthNotPermitted) onOauthNotPermitted();
        else if (this == InsufficientScope) onInsufficientScope();
        else if (this == InvalidQueryParams) onInvalidQueryParams();
        else if (this == InvalidPathParams) onInvalidPathParams();
        else if (this == HistoryWindowExceeded) onHistoryWindowExceeded();
        else if (this == RequestRangeExceeded) onRequestRangeExceeded();
        else otherwise(Value);
    }
}
