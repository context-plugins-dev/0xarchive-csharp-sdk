using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation;
using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Body of every non-2xx JSON response. <c>code</c> repeats the HTTP status, <c>error_code</c> is the stable machine-readable code (see <c>ErrorCode</c>), <c>error</c> is a human-readable message, and <c>request_id</c> identifies the request for support. Validation failures add <c>param</c> and, where the accepted set is fixed, <c>valid_values</c>. A 404 for a datatype the venue does not offer (<c>unsupported_for_venue</c>) adds <c>venue</c>, <c>datatype</c> and <c>available_on</c>; any other unknown path answers 404 <c>route_not_found</c>.
/// </summary>
public record ErrorResponseModel
{
    /// <summary>
    /// Always <c>false</c> on an error.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; } = false;

    /// <summary>
    /// HTTP status code.
    /// </summary>
    [JsonPropertyName("code")]
    public required int Code { get; init; }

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
    [JsonPropertyName("error_code")]
    public required ErrorCode ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable message. Wording can change; do not parse it.
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique request ID for support.
    /// </summary>
    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    /// <summary>
    /// The parameter that failed validation, when one did.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("param")]
    public string? Param { get; init; }

    /// <summary>
    /// Accepted values of <c>param</c>, when the set is fixed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valid_values")]
    public IReadOnlyList<string>? ValidValues { get; init; }

    /// <summary>
    /// <c>unsupported_for_venue</c> only: the venue the request asked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public string? Venue { get; init; }

    /// <summary>
    /// <c>unsupported_for_venue</c> and plan refusals (<c>forbidden</c>): the datatype the request asked for, as <c>GET /v1/capabilities</c> names it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datatype")]
    public string? Datatype { get; init; }

    /// <summary>
    /// <c>unsupported_for_venue</c> only: the venues and routes that serve the datatype.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("available_on")]
    public IReadOnlyList<AvailableOn>? AvailableOn { get; init; }

    /// <summary>
    /// <c>insufficient_credits</c> only: credits used this period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credits_used")]
    public long? CreditsUsed { get; init; }

    /// <summary>
    /// <c>insufficient_credits</c> only: the period's credit allowance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credits_limit")]
    public long? CreditsLimit { get; init; }

    /// <summary>
    /// <c>rate_limited</c> concurrency refusals only: simultaneous queries the plan allows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_concurrent")]
    public int? MaxConcurrent { get; init; }

    /// <summary>
    /// Present when the symbol exists on another venue: where to request it instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suggestion")]
    public Suggestion? Suggestion { get; init; }

    /// <summary>
    /// Plan refusals (<c>forbidden</c>) only: the plans that include the datatype.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("required_plans")]
    public IReadOnlyList<string>? RequiredPlans { get; init; }

    /// <summary>
    /// Plan refusals (<c>forbidden</c>) only: where to change plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upgrade_url")]
    [Format(FormatKind.Uri)]
    public string? UpgradeUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ErrorResponseModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Code.ValueEquals(other.Code)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && Error.ValueEquals(other.Error)
            && RequestId.ValueEquals(other.RequestId)
            && Param.ValueEquals(other.Param)
            && ValidValues.ValueEquals(other.ValidValues)
            && Venue.ValueEquals(other.Venue)
            && Datatype.ValueEquals(other.Datatype)
            && AvailableOn.ValueEquals(other.AvailableOn)
            && CreditsUsed.ValueEquals(other.CreditsUsed)
            && CreditsLimit.ValueEquals(other.CreditsLimit)
            && MaxConcurrent.ValueEquals(other.MaxConcurrent)
            && Suggestion.ValueEquals(other.Suggestion)
            && RequiredPlans.ValueEquals(other.RequiredPlans)
            && UpgradeUrl.ValueEquals(other.UpgradeUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Code);
        hash.AddValue(ErrorCode);
        hash.AddValue(Error);
        hash.AddValue(RequestId);
        hash.AddValue(Param);
        hash.AddValue(ValidValues);
        hash.AddValue(Venue);
        hash.AddValue(Datatype);
        hash.AddValue(AvailableOn);
        hash.AddValue(CreditsUsed);
        hash.AddValue(CreditsLimit);
        hash.AddValue(MaxConcurrent);
        hash.AddValue(Suggestion);
        hash.AddValue(RequiredPlans);
        hash.AddValue(UpgradeUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
