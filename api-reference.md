# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [Xarchive0Client](src/Xarchive0/Xarchive0Client.cs)

## DataQuality

> Source: [DataQuality](src/Xarchive0/Api/DataQuality.cs)

<details>
<summary><code>Task&lt;V1DataQualityCoverageResponse&gt; GetDataQualityCoverage(GetDataQualityCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get data coverage summary for supported venue families, including earliest/latest data, record counts, and completeness. Note: May take 30-60 seconds on first request (results are cached server-side for 5 minutes). Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetDataQualityCoverage(new GetDataQualityCoverageRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualityCoverageResponse
}
catch (ApiException<GetDataQualityCoverageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataQualityCoverageRequest](src/Xarchive0/Requests/DataQuality/GetDataQualityCoverageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualityCoverageResponse](src/Xarchive0/Models/AnyOf/V1DataQualityCoverageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetDataQualityCoverageError](src/Xarchive0/Errors/GetDataQualityCoverageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1DataQualityStatusResponse&gt; GetDataQualityStatus(GetDataQualityStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get overall system health status including per-exchange and per-data-type status. Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetDataQualityStatus(new GetDataQualityStatusRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualityStatusResponse
}
catch (ApiException<GetDataQualityStatusError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataQualityStatusRequest](src/Xarchive0/Requests/DataQuality/GetDataQualityStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualityStatusResponse](src/Xarchive0/Models/AnyOf/V1DataQualityStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetDataQualityStatusError](src/Xarchive0/Errors/GetDataQualityStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1DataQualityCoverageResponseGetExchangeCoverage&gt; GetExchangeCoverage(GetExchangeCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get data coverage for a specific exchange. Note: May take 30-60 seconds on first request (results are cached server-side for 5 minutes). Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetExchangeCoverage(new GetExchangeCoverageRequest
    {
        Exchange = Exchange.Hyperliquid,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualityCoverageResponseGetExchangeCoverage
}
catch (ApiException<GetExchangeCoverageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetExchangeCoverageRequest](src/Xarchive0/Requests/DataQuality/GetExchangeCoverageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualityCoverageResponseGetExchangeCoverage](src/Xarchive0/Models/AnyOf/V1DataQualityCoverageResponseGetExchangeCoverage.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetExchangeCoverageError](src/Xarchive0/Errors/GetExchangeCoverageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1DataQualityIncidentsResponseGetIncident&gt; GetIncident(GetIncidentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a specific incident by ID. Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetIncident(new GetIncidentRequest
    {
        Id = "some example string",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualityIncidentsResponseGetIncident
}
catch (ApiException<GetIncidentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIncidentRequest](src/Xarchive0/Requests/DataQuality/GetIncidentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualityIncidentsResponseGetIncident](src/Xarchive0/Models/AnyOf/V1DataQualityIncidentsResponseGetIncident.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetIncidentError](src/Xarchive0/Errors/GetIncidentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1DataQualityLatencyResponse&gt; GetLatencyMetrics(GetLatencyMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get current latency metrics for supported venue families including WebSocket, REST API, and data freshness. Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetLatencyMetrics(new GetLatencyMetricsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualityLatencyResponse
}
catch (ApiException<GetLatencyMetricsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLatencyMetricsRequest](src/Xarchive0/Requests/DataQuality/GetLatencyMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualityLatencyResponse](src/Xarchive0/Models/AnyOf/V1DataQualityLatencyResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLatencyMetricsError](src/Xarchive0/Errors/GetLatencyMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePositionsFreshnessArray&gt; GetPositionsFreshness(GetPositionsFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Freshness of each account positions product: latest live and hourly snapshots, live age, and how far the change log is built and final. Lighter on Robinhood Chain is listed once its positions routes are public.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetPositionsFreshness(new GetPositionsFreshnessRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponsePositionsFreshnessArray
}
catch (ApiException<GetPositionsFreshnessError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPositionsFreshnessRequest](src/Xarchive0/Requests/DataQuality/GetPositionsFreshnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionsFreshnessArray](src/Xarchive0/Models/ApiResponsePositionsFreshnessArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetPositionsFreshnessError](src/Xarchive0/Errors/GetPositionsFreshnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1DataQualitySlaResponse&gt; GetSlaMetrics(GetSlaMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get SLA compliance metrics for a specific month including uptime, completeness, and latency targets vs actuals. Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetSlaMetrics(new GetSlaMetricsRequest
    {
        Year = 2026,
        Month = 1,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualitySlaResponse
}
catch (ApiException<GetSlaMetricsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSlaMetricsRequest](src/Xarchive0/Requests/DataQuality/GetSlaMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualitySlaResponse](src/Xarchive0/Models/AnyOf/V1DataQualitySlaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetSlaMetricsError](src/Xarchive0/Errors/GetSlaMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1DataQualityCoverageResponseGetSymbolCoverage&gt; GetSymbolCoverage(GetSymbolCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get data coverage for a specific symbol on an exchange, including gap detection showing periods where data may be missing. Supports optional `from`/`to` query params (Unix ms) to bound the gap detection window (default: last 30 days). Returns empirical data cadence when sufficient data is available. Historical coverage uses hour-level granularity. Note: May take 30-60 seconds on first request (gap detection results are cached server-side for 1 hour). Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.GetSymbolCoverage(new GetSymbolCoverageRequest
    {
        Exchange = Exchange.Hyperliquid,
        Symbol = "BTC",
        From = 1704067200000L,
        To = 1706745600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualityCoverageResponseGetSymbolCoverage
}
catch (ApiException<GetSymbolCoverageError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSymbolCoverageRequest](src/Xarchive0/Requests/DataQuality/GetSymbolCoverageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualityCoverageResponseGetSymbolCoverage](src/Xarchive0/Models/AnyOf/V1DataQualityCoverageResponseGetSymbolCoverage.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetSymbolCoverageError](src/Xarchive0/Errors/GetSymbolCoverageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1DataQualityIncidentsResponse&gt; ListIncidents(ListIncidentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List data quality incidents with filtering and pagination. Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataQuality.ListIncidents(new ListIncidentsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1DataQualityIncidentsResponse
}
catch (ApiException<ListIncidentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIncidentsRequest](src/Xarchive0/Requests/DataQuality/ListIncidentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1DataQualityIncidentsResponse](src/Xarchive0/Models/AnyOf/V1DataQualityIncidentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListIncidentsError](src/Xarchive0/Errors/ListIncidentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3Liquidations

> Source: [Hip3Liquidations](src/Xarchive0/Api/Hip3Liquidations.cs)

<details>
<summary><code>Task&lt;ApiResponseLiquidationLevels&gt; GetHip3LiquidationLevels(GetHip3LiquidationLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Projected forced-liquidation levels computed from clearinghouse positions and margin state, aggregated into price buckets around the snapshot mark price. Snapshots are computed roughly every 5 minutes; the response's snapshot_ts identifies the snapshot served. Historical snapshots are retained from 2026-07-27: use the at parameter for a point-in-time read, or the /history variant to enumerate snapshots with cursor pagination. Available on every plan; the endpoint carries a premium per-request credit cost. Note: before 2026-07-27 this path served a pending trigger-order map; that data now lives at /orders/{symbol}/trigger-levels. For HIP-3, cross-margined exposure is reported in flagged_notional and excluded from buckets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3Liquidations.GetHip3LiquidationLevels(new GetHip3LiquidationLevelsRequest
    {
        Symbol = "xyz:TSLA",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLiquidationLevels
}
catch (ApiException<GetHip3LiquidationLevelsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3LiquidationLevelsRequest](src/Xarchive0/Requests/Hip3Liquidations/GetHip3LiquidationLevelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationLevels](src/Xarchive0/Models/ApiResponseLiquidationLevels.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3LiquidationLevelsError](src/Xarchive0/Errors/GetHip3LiquidationLevelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLiquidationLevelsHistory&gt; GetHip3LiquidationLevelsHistory(GetHip3LiquidationLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Historical liquidation-levels snapshots (about every 5 minutes, retained from 2026-07-27), ascending by `snapshot_ts`. Cursor pagination: pass `start`/`end`/`limit` and follow `meta.next_cursor` as the `cursor` parameter. `summary=true` omits only `levels` while retaining `snapshot_ts`, `block_number`, `mid_price`, `total_long`, `total_short`, and `flagged_notional`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3Liquidations.GetHip3LiquidationLevelsHistory(
        new GetHip3LiquidationLevelsHistoryRequest
        {
            Symbol = "xyz:TSLA",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseLiquidationLevelsHistory
}
catch (ApiException<GetHip3LiquidationLevelsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3LiquidationLevelsHistoryRequest](src/Xarchive0/Requests/Hip3Liquidations/GetHip3LiquidationLevelsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationLevelsHistory](src/Xarchive0/Models/ApiResponseLiquidationLevelsHistory.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3LiquidationLevelsHistoryError](src/Xarchive0/Errors/GetHip3LiquidationLevelsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3Orders

> Source: [Hip3Orders](src/Xarchive0/Api/Hip3Orders.cs)

<details>
<summary><code>Task&lt;ApiResponseTriggerLevels&gt; GetHip3TriggerLevels(GetHip3TriggerLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Currently pending stop-loss and take-profit trigger orders grouped into price buckets near the current mid/mark price. These are voluntary trigger orders, not projected forced liquidations; for forced-liquidation levels use /liquidations/{symbol}/levels. Current-state map: `as_of` is the block time of the newest trigger-order event it reflects and `as_of_block` the last block it reflects, both `null` when unknown. Historical snapshots (15-minute cadence, retained from 2026-07-27) are at the /history variant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3Orders.GetHip3TriggerLevels(new GetHip3TriggerLevelsRequest
    {
        Symbol = "xyz:TSLA",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTriggerLevels
}
catch (ApiException<GetHip3TriggerLevelsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3TriggerLevelsRequest](src/Xarchive0/Requests/Hip3Orders/GetHip3TriggerLevelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTriggerLevels](src/Xarchive0/Models/ApiResponseTriggerLevels.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3TriggerLevelsError](src/Xarchive0/Errors/GetHip3TriggerLevelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTriggerLevelsHistory&gt; GetHip3TriggerLevelsHistory(GetHip3TriggerLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Historical trigger-levels snapshots (15-minute cadence, retained from 2026-07-27), ascending by snapshot_ts. Cursor pagination: pass start/end/limit and follow meta.next_cursor as the cursor parameter. summary=true lists snapshots cheaply without histograms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3Orders.GetHip3TriggerLevelsHistory(new GetHip3TriggerLevelsHistoryRequest
    {
        Symbol = "xyz:TSLA",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTriggerLevelsHistory
}
catch (ApiException<GetHip3TriggerLevelsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3TriggerLevelsHistoryRequest](src/Xarchive0/Requests/Hip3Orders/GetHip3TriggerLevelsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTriggerLevelsHistory](src/Xarchive0/Models/ApiResponseTriggerLevelsHistory.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3TriggerLevelsHistoryError](src/Xarchive0/Errors/GetHip3TriggerLevelsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsBreadth

> Source: [Hip3BuilderPerpsBreadth](src/Xarchive0/Api/Hip3BuilderPerpsBreadth.cs)

<details>
<summary><code>Task&lt;ApiResponseMaBreadthReadingArray&gt; GetHip3BreadthAboveMa(GetHip3BreadthAboveMaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the share of HIP-3 perps above their n-day moving average, bucket by bucket, with the quartiles of how far above or below they are. `n` is required: 5, 20, 50 or 200. Method `ma-breadth/1`: every perp HIP-3 builders have listed is a candidate from its first one-minute candle on. A candidate's price is its last one-minute close before the reading; one with no close in the 24 hours before is excluded as `excluded_stale_price`, which is where a delisted perp is counted. Its average is the mean of its daily closes (each UTC day's last one-minute close, carried through a day without one) over the n UTC days before the reading's day; a younger perp is excluded as `excluded_short_history`. `value_pct` and `distance` are null when nothing is eligible, never 0. `coverage_ratio` depends on n and falls as perps delist: it is not a data-quality measure and is not comparable with breadth above session VWAP. Included with the Build, Pro, Scale and Enterprise plans. A key on another plan receives 403 `forbidden` naming the dataset, the plans that include it and where to upgrade, and is not charged.

**Coverage:** each n starts on its own date: n = 5 from 2025-12-27, n = 20 from 2026-01-11, n = 50 from 2026-02-10 and n = 200 from 2026-07-10, each at 00:00 UTC. A window that ends before its n's start is empty with `meta.coverage_from` and `meta.notice`; a window that straddles it is served from it.

**Buckets:** each bucket carries its last reading, as of its end (`calculated_at`); the bucket still forming carries the reading as of the newest settled minute, about 4 minutes before now. Percentages are never averaged across buckets. Buckets open on UTC epoch boundaries (`1d` is the UTC day).

**Pagination:** a page holds up to `limit` buckets whose open is in `[start, end]`, oldest first. Set both `start` and `end` when paging, because the default window moves with the clock, and pass `meta.next_cursor` back with the other parameters unchanged until `meta.has_more` is `false`. The cursor is opaque and is not a `calculated_at` value.

**Finality:** `is_final` is true once every candle the reading uses is final; such a reading changes only if those candles are rebuilt.

**Credits:** 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsBreadth.GetHip3BreadthAboveMa(new GetHip3BreadthAboveMaRequest
    {
        N = NVariantBhuskm.Value5,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMaBreadthReadingArray
}
catch (ApiException<GetHip3BreadthAboveMaError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3BreadthAboveMaRequest](src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveMaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMaBreadthReadingArray](src/Xarchive0/Models/ApiResponseMaBreadthReadingArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3BreadthAboveMaError](src/Xarchive0/Errors/GetHip3BreadthAboveMaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMaBreadthReading&gt; GetHip3BreadthAboveMaCurrent(GetHip3BreadthAboveMaCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the newest one-minute reading of the share of HIP-3 perps above their n-day moving average, as of the newest settled minute, about 4 minutes before now. It takes `n` only and answers 400 `invalid_parameter` for any window parameter; use the history route for a window. `n` is required: 5, 20, 50 or 200. Method `ma-breadth/1`: every perp HIP-3 builders have listed is a candidate from its first one-minute candle on. A candidate's price is its last one-minute close before the reading; one with no close in the 24 hours before is excluded as `excluded_stale_price`, which is where a delisted perp is counted. Its average is the mean of its daily closes (each UTC day's last one-minute close, carried through a day without one) over the n UTC days before the reading's day; a younger perp is excluded as `excluded_short_history`. `value_pct` and `distance` are null when nothing is eligible, never 0. `coverage_ratio` depends on n and falls as perps delist: it is not a data-quality measure and is not comparable with breadth above session VWAP. Included with the Build, Pro, Scale and Enterprise plans. A key on another plan receives 403 `forbidden` naming the dataset, the plans that include it and where to upgrade, and is not charged.

**Coverage:** each n starts on its own date: n = 5 from 2025-12-27, n = 20 from 2026-01-11, n = 50 from 2026-02-10 and n = 200 from 2026-07-10, each at 00:00 UTC.

**Credits:** 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsBreadth.GetHip3BreadthAboveMaCurrent(
        new GetHip3BreadthAboveMaCurrentRequest
        {
            N = NVariantBhuskm.Value5,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseMaBreadthReading
}
catch (ApiException<GetHip3BreadthAboveMaCurrentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3BreadthAboveMaCurrentRequest](src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveMaCurrentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMaBreadthReading](src/Xarchive0/Models/ApiResponseMaBreadthReading.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3BreadthAboveMaCurrentError](src/Xarchive0/Errors/GetHip3BreadthAboveMaCurrentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseBreadthSnapshotArray&gt; GetHip3BreadthAboveVwap(GetHip3BreadthAboveVwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical aggregate HIP-3 breadth snapshots. Each row reports the percentage of eligible instruments above their current UTC-session VWAP and its auditable counts. Eligibility excludes instruments with no session volume or a last completed candle older than 5 minutes, so coverage varies by market hours. `start` and `end` are Unix timestamps in milliseconds. If omitted, `start` defaults independently to now minus 24 hours and `end` defaults to now; the start default is not derived from a supplied `end`. The optional `interval` downsamples by selecting the last stored snapshot in each bucket; percentages are never averaged because the denominator can vary. The optional `cursor` is an epoch-millisecond timestamp from `meta.next_cursor` and is exclusive. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. `calculated_at` is the UTC cutoff used to calculate each validated snapshot, not a source-freshness guarantee. HIP-3 history begins 2026-08-28; there is no pre-launch history.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsBreadth.GetHip3BreadthAboveVwap(new GetHip3BreadthAboveVwapRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseBreadthSnapshotArray
}
catch (ApiException<GetHip3BreadthAboveVwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3BreadthAboveVwapRequest](src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveVwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseBreadthSnapshotArray](src/Xarchive0/Models/ApiResponseBreadthSnapshotArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3BreadthAboveVwapError](src/Xarchive0/Errors/GetHip3BreadthAboveVwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseBreadthSnapshot&gt; GetHip3BreadthAboveVwapCurrent(GetHip3BreadthAboveVwapCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest validated aggregate percentage of eligible HIP-3 instruments trading above their current UTC-session VWAP. Each instrument contributes one vote; VWAP uses candle quote volume divided by base volume and compares the last completed 1-minute candle close. The session resets at 00:00 UTC. Instruments with no session volume or a last completed candle older than 5 minutes are excluded, so coverage varies by market hours. `value_pct` is null when no instruments are eligible, never 0. HIP-3 `namespaces` maps are keyed by builder namespace when counts are nonzero; this route is aggregate-only and does not expose per-symbol VWAPs. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. `calculated_at` is the UTC cutoff used to calculate the validated snapshot, not a source-freshness guarantee. HIP-3 history begins 2026-08-28; there is no pre-launch history.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsBreadth.GetHip3BreadthAboveVwapCurrent(
        new GetHip3BreadthAboveVwapCurrentRequest { XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseBreadthSnapshot
}
catch (ApiException<GetHip3BreadthAboveVwapCurrentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3BreadthAboveVwapCurrentRequest](src/Xarchive0/Requests/Hip3BuilderPerpsBreadth/GetHip3BreadthAboveVwapCurrentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseBreadthSnapshot](src/Xarchive0/Models/ApiResponseBreadthSnapshot.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3BreadthAboveVwapCurrentError](src/Xarchive0/Errors/GetHip3BreadthAboveVwapCurrentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsCandles

> Source: [Hip3BuilderPerpsCandles](src/Xarchive0/Api/Hip3BuilderPerpsCandles.cs)

<details>
<summary><code>Task&lt;ApiResponseCandleArray&gt; GetHip3Candles(GetHip3CandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical OHLCV candle data aggregated from HIP-3 trades. Coverage is symbol-specific; verify the selected market before choosing a time range.

**Available Intervals:** 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsCandles.GetHip3Candles(new GetHip3CandlesRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCandleArray
}
catch (ApiException<GetHip3CandlesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3CandlesRequest](src/Xarchive0/Requests/Hip3BuilderPerpsCandles/GetHip3CandlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCandleArray](src/Xarchive0/Models/ApiResponseCandleArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3CandlesError](src/Xarchive0/Errors/GetHip3CandlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsConvenience

> Source: [Hip3BuilderPerpsConvenience](src/Xarchive0/Api/Hip3BuilderPerpsConvenience.cs)

<details>
<summary><code>Task&lt;ApiResponseCvdBucketArray&gt; GetHip3Cvd(GetHip3CvdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get cumulative volume delta buckets for a HIP-3 builder-perp symbol: taker buy and sell notional per bucket, their difference, and a running total. Intervals of 1h and longer roll up hourly totals; 1m, 5m, 15m and 30m are summed from taker fills. Live responses currently meter this route at 1 credit per request. Preserve the builder prefix and symbol case.

**Buckets:** each bucket is labelled by its open time in UTC and is omitted when it holds no trades. 4h, 1d and 1w buckets open on UTC epoch boundaries, so 1w buckets open on Thursdays. Below 1h, a bucket is returned when it opens inside `[start, end]`, and it always covers its full interval. From 1h up, each bucket sums the hours that open inside `[start, end]`, so at 4h, 1d and 1w the first and last buckets of a window can be partial.

**Pagination:** a page holds up to `limit` buckets (default 500, max 10000). While more buckets may follow inside `[start, end]`, `meta.next_cursor` is set: pass it back as `cursor` with `start`, `end` and `interval` unchanged, and stop when it is absent. Below 1h a page can hold fewer than `limit` buckets and still carry a cursor, so stop on the cursor, not on a short page. At the default `limit`, a window of up to 500 buckets is always one page. Without `start` or `cursor`, the response is the newest `limit` buckets of the 24 hours before `end` (or before now, when `end` is later), with no cursor.

**Running total:** `cumulative_delta` is a running total of `delta` from the first bucket of each response, so it restarts on every page. To join pages, rebuild it from `delta`. A response that is one page of several says so in `meta.notice`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsConvenience.GetHip3Cvd(new GetHip3CvdRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCvdBucketArray
}
catch (ApiException<GetHip3CvdError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3CvdRequest](src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3CvdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCvdBucketArray](src/Xarchive0/Models/ApiResponseCvdBucketArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3CvdError](src/Xarchive0/Errors/GetHip3CvdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCoinFreshness&gt; GetHip3Freshness(GetHip3FreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check when data was last updated for each data type for a specific HIP-3 coin. Coin names are case-sensitive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsConvenience.GetHip3Freshness(new GetHip3FreshnessRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinFreshness
}
catch (ApiException<GetHip3FreshnessError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3FreshnessRequest](src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3FreshnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinFreshness](src/Xarchive0/Models/ApiResponseCoinFreshness.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3FreshnessError](src/Xarchive0/Errors/GetHip3FreshnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePriceSnapshotArray&gt; GetHip3PriceHistory(GetHip3PriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get mark/oracle/mid price history. Lightweight projection of open interest data. Coin names are case-sensitive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsConvenience.GetHip3PriceHistory(new GetHip3PriceHistoryRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponsePriceSnapshotArray
}
catch (ApiException<GetHip3PriceHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3PriceHistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3PriceHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePriceSnapshotArray](src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3PriceHistoryError](src/Xarchive0/Errors/GetHip3PriceHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCoinSummary&gt; GetHip3Summary(GetHip3SummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a combined market summary including price, mid price, funding, and open interest in a single call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsConvenience.GetHip3Summary(new GetHip3SummaryRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinSummary
}
catch (ApiException<GetHip3SummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3SummaryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsConvenience/GetHip3SummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinSummary](src/Xarchive0/Models/ApiResponseCoinSummary.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3SummaryError](src/Xarchive0/Errors/GetHip3SummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsFullDepthL2OrderBook

> Source: [Hip3BuilderPerpsFullDepthL2OrderBook](src/Xarchive0/Api/Hip3BuilderPerpsFullDepthL2OrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseL2OrderBookDiffArray&gt; GetHip3FullDepthL2Diffs(GetHip3FullDepthL2DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get tick-level aggregate L2 diffs derived from L4 deltas for HIP-3.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsFullDepthL2OrderBook.GetHip3FullDepthL2Diffs(
        new GetHip3FullDepthL2DiffsRequest
        {
            Symbol = "km:US500",
            Start = 1767225600000L,
            End = 1767229200000L,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseL2OrderBookDiffArray
}
catch (ApiException<GetHip3FullDepthL2DiffsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3FullDepthL2DiffsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsFullDepthL2OrderBook/GetHip3FullDepthL2DiffsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL2OrderBookDiffArray](src/Xarchive0/Models/ApiResponseL2OrderBookDiffArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3FullDepthL2DiffsError](src/Xarchive0/Errors/GetHip3FullDepthL2DiffsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFullDepthL2OrderBookArray&gt; GetHip3FullDepthL2History(GetHip3FullDepthL2HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get paginated full-depth L2 checkpoint snapshots derived from L4 data for HIP-3 from April 1, 2026 01:09 UTC onward. The route returns full checkpoint depth; it does not currently accept a per-request depth override.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsFullDepthL2OrderBook.GetHip3FullDepthL2History(
        new GetHip3FullDepthL2HistoryRequest
        {
            Symbol = "km:US500",
            Start = 1767225600000L,
            End = 1767229200000L,
            Depth = 200,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseFullDepthL2OrderBookArray
}
catch (ApiException<GetHip3FullDepthL2HistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3FullDepthL2HistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsFullDepthL2OrderBook/GetHip3FullDepthL2HistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFullDepthL2OrderBookArray](src/Xarchive0/Models/ApiResponseFullDepthL2OrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3FullDepthL2HistoryError](src/Xarchive0/Errors/GetHip3FullDepthL2HistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFullDepthL2OrderBook&gt; GetHip3FullDepthL2Orderbook(GetHip3FullDepthL2OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a full-depth aggregated L2 order book snapshot derived from L4 data for HIP-3. Use this route when you need full-depth aggregated L2 from April 1, 2026 01:09 UTC onward. The native /orderbook route remains capped at 20 venue-native levels.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsFullDepthL2OrderBook.GetHip3FullDepthL2Orderbook(
        new GetHip3FullDepthL2OrderbookRequest
        {
            Symbol = "km:US500",
            Timestamp = 1767225600000L,
            Depth = 200,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseFullDepthL2OrderBook
}
catch (ApiException<GetHip3FullDepthL2OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3FullDepthL2OrderbookRequest](src/Xarchive0/Requests/Hip3BuilderPerpsFullDepthL2OrderBook/GetHip3FullDepthL2OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFullDepthL2OrderBook](src/Xarchive0/Models/ApiResponseFullDepthL2OrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3FullDepthL2OrderbookError](src/Xarchive0/Errors/GetHip3FullDepthL2OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsFunding

> Source: [Hip3BuilderPerpsFunding](src/Xarchive0/Api/Hip3BuilderPerpsFunding.cs)

<details>
<summary><code>Task&lt;ApiResponseFundingRate&gt; GetCurrentHip3Funding(GetCurrentHip3FundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest funding rate for a HIP-3 Builder Perps coin. Availability is symbol-specific; inspect `/v1/symbols` `coverage_by_type.funding` before relying on the route.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsFunding.GetCurrentHip3Funding(new GetCurrentHip3FundingRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRate
}
catch (ApiException<GetCurrentHip3FundingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentHip3FundingRequest](src/Xarchive0/Requests/Hip3BuilderPerpsFunding/GetCurrentHip3FundingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRate](src/Xarchive0/Models/ApiResponseFundingRate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentHip3FundingError](src/Xarchive0/Errors/GetCurrentHip3FundingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFundingRateArray&gt; GetHip3FundingHistory(GetHip3FundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical funding rates for a HIP-3 Builder Perps coin. Coverage is symbol-specific; inspect `/v1/symbols` `coverage_by_type.funding` before choosing a time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsFunding.GetHip3FundingHistory(new GetHip3FundingHistoryRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRateArray
}
catch (ApiException<GetHip3FundingHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3FundingHistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsFunding/GetHip3FundingHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRateArray](src/Xarchive0/Models/ApiResponseFundingRateArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3FundingHistoryError](src/Xarchive0/Errors/GetHip3FundingHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsInstruments

> Source: [Hip3BuilderPerpsInstruments](src/Xarchive0/Api/Hip3BuilderPerpsInstruments.cs)

<details>
<summary><code>Task&lt;ApiResponseHip3Instrument&gt; GetHip3Instrument(GetHip3InstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a specific HIP-3 instrument by coin name with latest market data. Coin names are case-sensitive (e.g., km:US500, xyz:XYZ100).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsInstruments.GetHip3Instrument(new GetHip3InstrumentRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip3Instrument
}
catch (ApiException<GetHip3InstrumentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3InstrumentRequest](src/Xarchive0/Requests/Hip3BuilderPerpsInstruments/GetHip3InstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip3Instrument](src/Xarchive0/Models/ApiResponseHip3Instrument.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3InstrumentError](src/Xarchive0/Errors/GetHip3InstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseHip3InstrumentArray&gt; ListHip3Instruments(ListHip3InstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List currently available HIP-3 builder-deployed perpetuals with latest market data (mark price, open interest, mid price). Use this route for discovery before selecting a symbol-specific data route.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsInstruments.ListHip3Instruments(new ListHip3InstrumentsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip3InstrumentArray
}
catch (ApiException<ListHip3InstrumentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHip3InstrumentsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsInstruments/ListHip3InstrumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip3InstrumentArray](src/Xarchive0/Models/ApiResponseHip3InstrumentArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListHip3InstrumentsError](src/Xarchive0/Errors/ListHip3InstrumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsL4OrderBook

> Source: [Hip3BuilderPerpsL4OrderBook](src/Xarchive0/Api/Hip3BuilderPerpsL4OrderBook.cs)

<details>
<summary><code>Task&lt;V1HyperliquidHip3OrderbookL4DiffsResponse&gt; GetHip3L4Diffs(GetHip3L4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get per-order diff events for the HIP-3 L4 orderbook. Each diff represents an individual order placement, modification, fill, or cancellation. Diff items may include an optional insert_before field (order ID or null): for a new ALO order granted queue priority, it names the resting order this one is inserted ahead of within its price level. null or absent means tail append. Present on data from 2026-07-21 onward.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsL4OrderBook.GetHip3L4Diffs(new GetHip3L4DiffsRequest
    {
        Symbol = "km:US500",
        Start = 1767225600000L,
        End = 1767312000000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip3OrderbookL4DiffsResponse
}
catch (ApiException<GetHip3L4DiffsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3L4DiffsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsL4OrderBook/GetHip3L4DiffsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip3OrderbookL4DiffsResponse](src/Xarchive0/Models/V1HyperliquidHip3OrderbookL4DiffsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3L4DiffsError](src/Xarchive0/Errors/GetHip3L4DiffsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBookArray&gt; GetHip3L4History(GetHip3L4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical L4 orderbook checkpoint list for a HIP-3 symbol. Each checkpoint is a full L4 snapshot that can be used as a starting point for replay. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsL4OrderBook.GetHip3L4History(new GetHip3L4HistoryRequest
    {
        Symbol = "km:US500",
        Start = 1767225600000L,
        End = 1767312000000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBookArray
}
catch (ApiException<GetHip3L4HistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3L4HistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsL4OrderBook/GetHip3L4HistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBookArray](src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3L4HistoryError](src/Xarchive0/Errors/GetHip3L4HistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBook&gt; GetHip3L4Orderbook(GetHip3L4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the all-level L4 (individual order-level) orderbook reconstruction for a HIP-3 symbol. Shows resting orders across all served levels with price, size, and order ID. Returns the latest snapshot if no timestamp is provided. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsL4OrderBook.GetHip3L4Orderbook(new GetHip3L4OrderbookRequest
    {
        Symbol = "km:US500",
        Timestamp = 1767225600000L,
        Depth = 20L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBook
}
catch (ApiException<GetHip3L4OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3L4OrderbookRequest](src/Xarchive0/Requests/Hip3BuilderPerpsL4OrderBook/GetHip3L4OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBook](src/Xarchive0/Models/ApiResponseL4OrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3L4OrderbookError](src/Xarchive0/Errors/GetHip3L4OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsLiquidations

> Source: [Hip3BuilderPerpsLiquidations](src/Xarchive0/Api/Hip3BuilderPerpsLiquidations.cs)

<details>
<summary><code>Task&lt;ApiResponseLiquidationVolumeArray&gt; GetHip3LiquidationVolume(GetHip3LiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get aggregated liquidation-related volume in time-bucketed intervals for a HIP-3 symbol. total_* covers all liquidation rows; long_* and short_* are directional-family subtotals and may not sum to total when upstream emits unclassified directions. Coverage is symbol-specific; verify the selected market before choosing a time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsLiquidations.GetHip3LiquidationVolume(
        new GetHip3LiquidationVolumeRequest
        {
            Symbol = "hyna:BTC",
            Start = 1769922000000L,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseLiquidationVolumeArray
}
catch (ApiException<GetHip3LiquidationVolumeError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3LiquidationVolumeRequest](src/Xarchive0/Requests/Hip3BuilderPerpsLiquidations/GetHip3LiquidationVolumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationVolumeArray](src/Xarchive0/Models/ApiResponseLiquidationVolumeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3LiquidationVolumeError](src/Xarchive0/Errors/GetHip3LiquidationVolumeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLiquidationArray&gt; GetHip3Liquidations(GetHip3LiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get liquidation-related fills for a HIP-3 symbol. Results can include liquidated-user rows plus counterparty/open-side rows. Coverage is symbol-specific; verify the selected market before choosing a time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsLiquidations.GetHip3Liquidations(new GetHip3LiquidationsRequest
    {
        Symbol = "hyna:BTC",
        Start = 1769922000000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLiquidationArray
}
catch (ApiException<GetHip3LiquidationsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3LiquidationsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsLiquidations/GetHip3LiquidationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationArray](src/Xarchive0/Models/ApiResponseLiquidationArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3LiquidationsError](src/Xarchive0/Errors/GetHip3LiquidationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsOpenInterest

> Source: [Hip3BuilderPerpsOpenInterest](src/Xarchive0/Api/Hip3BuilderPerpsOpenInterest.cs)

<details>
<summary><code>Task&lt;ApiResponseOpenInterest&gt; GetCurrentHip3OpenInterest(GetCurrentHip3OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest open interest value for a HIP-3 Builder Perps coin. Availability is symbol-specific; inspect `/v1/symbols` `coverage_by_type.oi` before relying on the route.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOpenInterest.GetCurrentHip3OpenInterest(
        new GetCurrentHip3OpenInterestRequest { Symbol = "km:US500", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseOpenInterest
}
catch (ApiException<GetCurrentHip3OpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentHip3OpenInterestRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOpenInterest/GetCurrentHip3OpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterest](src/Xarchive0/Models/ApiResponseOpenInterest.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentHip3OpenInterestError](src/Xarchive0/Errors/GetCurrentHip3OpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOpenInterestArray&gt; GetHip3OpenInterest(GetHip3OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical open interest data for a HIP-3 Builder Perps coin. Coverage is symbol-specific; inspect `/v1/symbols` `coverage_by_type.oi` before choosing a time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOpenInterest.GetHip3OpenInterest(new GetHip3OpenInterestRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOpenInterestArray
}
catch (ApiException<GetHip3OpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3OpenInterestRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOpenInterest/GetHip3OpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterestArray](src/Xarchive0/Models/ApiResponseOpenInterestArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3OpenInterestError](src/Xarchive0/Errors/GetHip3OpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsOracle

> Source: [Hip3BuilderPerpsOracle](src/Xarchive0/Api/Hip3BuilderPerpsOracle.cs)

<details>
<summary><code>Task&lt;ApiResponseHip3OracleDiscoveryBounds&gt; GetHip3OracleDiscoveryBounds(GetHip3OracleDiscoveryBoundsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the instantaneous discovery bounds for a HIP-3 market using the current reference price and max leverage. The full ratcheted range can be wider when deployer-specific reset config applies. Live responses currently meter this route at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOracle.GetHip3OracleDiscoveryBounds(
        new GetHip3OracleDiscoveryBoundsRequest { Symbol = "km:US500", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseHip3OracleDiscoveryBounds
}
catch (ApiException<GetHip3OracleDiscoveryBoundsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3OracleDiscoveryBoundsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOracle/GetHip3OracleDiscoveryBoundsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip3OracleDiscoveryBounds](src/Xarchive0/Models/ApiResponseHip3OracleDiscoveryBounds.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3OracleDiscoveryBoundsError](src/Xarchive0/Errors/GetHip3OracleDiscoveryBoundsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseHip3OracleExternalPrice&gt; GetHip3OracleExternalPrice(GetHip3OracleExternalPriceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest deployer-pushed external reference price and mark price for a HIP-3 market. Live responses currently meter this route at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOracle.GetHip3OracleExternalPrice(new GetHip3OracleExternalPriceRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip3OracleExternalPrice
}
catch (ApiException<GetHip3OracleExternalPriceError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3OracleExternalPriceRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOracle/GetHip3OracleExternalPriceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip3OracleExternalPrice](src/Xarchive0/Models/ApiResponseHip3OracleExternalPrice.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3OracleExternalPriceError](src/Xarchive0/Errors/GetHip3OracleExternalPriceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsOrderBook

> Source: [Hip3BuilderPerpsOrderBook](src/Xarchive0/Api/Hip3BuilderPerpsOrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseOrderBook&gt; GetHip3Orderbook(GetHip3OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest venue-native HIP-3 L2 order book snapshot, or a snapshot at a specific timestamp. This native route is capped at the 20 price levels per side provided by Hyperliquid source snapshots. Use `/v1/hyperliquid/hip3/orderbook/{symbol}/l2` for full-depth aggregated L2 derived from L4. Coverage is symbol-specific; inspect `/v1/symbols` `coverage_by_type.orderbook` before relying on historical availability.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOrderBook.GetHip3Orderbook(new GetHip3OrderbookRequest
    {
        Symbol = "km:US500",
        Timestamp = 1739750400000L,
        Depth = 20,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBook
}
catch (ApiException<GetHip3OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3OrderbookRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOrderBook/GetHip3OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBook](src/Xarchive0/Models/ApiResponseOrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3OrderbookError](src/Xarchive0/Errors/GetHip3OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBookArray&gt; GetHip3OrderbookHistory(GetHip3OrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical venue-native HIP-3 L2 order book snapshots within a time range. Historical windows use `start` and `end` Unix-millisecond query parameters. This native route is capped at 20 price levels per side; use `/v1/hyperliquid/hip3/orderbook/{symbol}/l2/history` for full-depth checkpoint history derived from L4.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOrderBook.GetHip3OrderbookHistory(new GetHip3OrderbookHistoryRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBookArray
}
catch (ApiException<GetHip3OrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3OrderbookHistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOrderBook/GetHip3OrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBookArray](src/Xarchive0/Models/ApiResponseOrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3OrderbookHistoryError](src/Xarchive0/Errors/GetHip3OrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsOrders

> Source: [Hip3BuilderPerpsOrders](src/Xarchive0/Api/Hip3BuilderPerpsOrders.cs)

<details>
<summary><code>Task&lt;V1HyperliquidHip3OrdersFlowResponse&gt; GetHip3OrderFlow(GetHip3OrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get order flow aggregation for a HIP-3 symbol, in buckets of `interval` (1m by default). Shows order placement and cancellation rates over time.

**Buckets:** each bucket is labelled by its open time in UTC, and buckets open on multiples of the bucket width since the Unix epoch. A bucket with no order events is omitted. A bucket counts only the events inside `[start, end)`, so when `start` or `end` falls inside a bucket, that first or last bucket is partial; `start` and `end` on bucket opens give whole buckets.

**Pagination:** results are oldest first. When `meta.has_more` is `true`, pass the string `meta.next_cursor` unchanged as `cursor` with the same filters to get the next page. Stop when `meta.has_more` is `false`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOrders.GetHip3OrderFlow(new GetHip3OrderFlowRequest
    {
        Symbol = "km:US500",
        Start = 1767225600000L,
        End = 1767225600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip3OrdersFlowResponse
}
catch (ApiException<GetHip3OrderFlowError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3OrderFlowRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3OrderFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip3OrdersFlowResponse](src/Xarchive0/Models/V1HyperliquidHip3OrdersFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3OrderFlowError](src/Xarchive0/Errors/GetHip3OrderFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidHip3OrdersHistoryResponse&gt; GetHip3OrderHistory(GetHip3OrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get order lifecycle events for a HIP-3 symbol. Includes order placements, modifications, fills, cancellations, and triggers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOrders.GetHip3OrderHistory(new GetHip3OrderHistoryRequest
    {
        Symbol = "km:US500",
        Start = 1767225600000L,
        End = 1767225600000L,
        Status = "filled",
        OrderType = "Limit",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip3OrdersHistoryResponse
}
catch (ApiException<GetHip3OrderHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3OrderHistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3OrderHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip3OrdersHistoryResponse](src/Xarchive0/Models/V1HyperliquidHip3OrdersHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3OrderHistoryError](src/Xarchive0/Errors/GetHip3OrderHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidHip3OrdersTpslResponse&gt; GetHip3Tpsl(GetHip3TpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get take-profit and stop-loss order events for a HIP-3 symbol. Shows TP/SL placements, triggers, and cancellations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOrders.GetHip3Tpsl(new GetHip3TpslRequest
    {
        Symbol = "km:US500",
        Start = 1767225600000L,
        End = 1767225600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip3OrdersTpslResponse
}
catch (ApiException<GetHip3TpslError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3TpslRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3TpslRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip3OrdersTpslResponse](src/Xarchive0/Models/V1HyperliquidHip3OrdersTpslResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3TpslError](src/Xarchive0/Errors/GetHip3TpslError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTwapArray&gt; GetHip3Twap(GetHip3TwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TWAP order status events: `activated`, `waitingForTrigger`, `finished`, `terminated`, `stopped`, and `error`. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one HIP-3 market. History starts June 17, 2026 18:00 UTC; a window that ends before then returns an empty page with `meta.coverage_from` and `meta.notice`. Events are ordered oldest first. Page with `meta.next_cursor` until `meta.has_more` is false. A page never ends partway through a millisecond, so it can hold fewer events than `limit`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOrders.GetHip3Twap(new GetHip3TwapRequest
    {
        Symbol = "xyz:XYZ100",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTwapArray
}
catch (ApiException<GetHip3TwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3TwapRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3TwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTwapArray](src/Xarchive0/Models/ApiResponseTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3TwapError](src/Xarchive0/Errors/GetHip3TwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTwapArray&gt; GetHip3UserTwap(GetHip3UserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TWAP order status events: `activated`, `waitingForTrigger`, `finished`, `terminated`, `stopped`, and `error`. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one wallet on HIP-3 markets. History starts June 17, 2026 18:00 UTC. Events are ordered oldest first. Page with `meta.next_cursor` until `meta.has_more` is false. A page never ends partway through a millisecond, so it can hold fewer events than `limit`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsOrders.GetHip3UserTwap(new GetHip3UserTwapRequest
    {
        User = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTwapArray
}
catch (ApiException<GetHip3UserTwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3UserTwapRequest](src/Xarchive0/Requests/Hip3BuilderPerpsOrders/GetHip3UserTwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTwapArray](src/Xarchive0/Models/ApiResponseTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3UserTwapError](src/Xarchive0/Errors/GetHip3UserTwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsPositions

> Source: [Hip3BuilderPerpsPositions](src/Xarchive0/Api/Hip3BuilderPerpsPositions.cs)

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetHip3AllPositions(GetHip3AllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position across all markets at one committed hourly snapshot (default: the latest), for bulk loading. Each row carries `snapshot_ts`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3AllPositions(new GetHip3AllPositionsRequest
    {
        Hour = 1789999200000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetHip3AllPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3AllPositionsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3AllPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3AllPositionsError](src/Xarchive0/Errors/GetHip3AllPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetHip3MarketPositions(GetHip3MarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position in one market at the latest live snapshot, or at the committed hourly snapshot `hour`, sorted by position value, largest first. The first page carries `meta.totals` over the whole filtered set. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3MarketPositions(new GetHip3MarketPositionsRequest
    {
        Symbol = "xyz:TSLA",
        Hour = 1789999200000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetHip3MarketPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3MarketPositionsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3MarketPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3MarketPositionsError](src/Xarchive0/Errors/GetHip3MarketPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionsSummaryArray&gt; GetHip3MarketPositionsSummary(GetHip3MarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Long and short counts, sizes, values, average entries, and top-10 concentration for one market. Without `start` and `end`, one point at the latest live snapshot; with them, one point per committed hour in `[start, end)`, at most 168 hours per page. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3MarketPositionsSummary(
        new GetHip3MarketPositionsSummaryRequest
        {
            Symbol = "xyz:TSLA",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseMarketPositionsSummaryArray
}
catch (ApiException<GetHip3MarketPositionsSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3MarketPositionsSummaryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3MarketPositionsSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionsSummaryArray](src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3MarketPositionsSummaryError](src/Xarchive0/Errors/GetHip3MarketPositionsSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetHip3WalletAccount(GetHip3WalletAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clearinghouse account summary of one wallet at the latest live snapshot: account value, margin used, and position totals. HIP-3 keeps one account per dex: the response has one row per dex, or one row with `dex`. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3WalletAccount(new GetHip3WalletAccountRequest
    {
        Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        Dex = "xyz",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetHip3WalletAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3WalletAccountRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3WalletAccountError](src/Xarchive0/Errors/GetHip3WalletAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetHip3WalletAccountHistory(GetHip3WalletAccountHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly account summaries of one wallet in `[start, end)`, each with `snapshot_ts`. Takes no `symbol` filter. Hourly history starts June 7, 2026 18:00 UTC. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3WalletAccountHistory(
        new GetHip3WalletAccountHistoryRequest
        {
            Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
            Dex = "xyz",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetHip3WalletAccountHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3WalletAccountHistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletAccountHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3WalletAccountHistoryError](src/Xarchive0/Errors/GetHip3WalletAccountHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFundingPaymentArray&gt; GetHip3WalletFunding(GetHip3WalletFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Funding one wallet paid or received in `[start, end)` on HIP-3 dex markets: one row per position per hourly settlement, ordered by timestamp, then symbol. `funding_amount` is the wallet's cash flow in the market's collateral: positive when received, negative when paid. One request covers at most 31 days; page through longer histories one window at a time. Funding payments start October 13, 2025 13:00 UTC; an empty window before that carries `meta.coverage_from` and `meta.notice`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3WalletFunding(new GetHip3WalletFundingRequest
    {
        Address = "0x5b5d51203a0f9079f8aeb098a6523a13f298c060",
        Start = DateTimeOffset.Parse("2026-11-06T00:00:00Z"),
        End = DateTimeOffset.Parse("2026-11-06T02:00:00Z"),
        Symbol = "xyz:GOLD",
        Dex = "xyz",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingPaymentArray
}
catch (ApiException<GetHip3WalletFundingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3WalletFundingRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletFundingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingPaymentArray](src/Xarchive0/Models/ApiResponseFundingPaymentArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3WalletFundingError](src/Xarchive0/Errors/GetHip3WalletFundingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePositionChangeArray&gt; GetHip3WalletPositionChanges(GetHip3WalletPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Position change log of one wallet in `[start, end)`: every trade, liquidation, deleverage, or settlement leg with the position before and after, in timestamp order. `end` is clamped to `meta.built_through`. A window too large to answer in time returns an error asking for a narrower one. The change log starts October 13, 2025; hourly history starts June 7, 2026 18:00 UTC (later for some dexes); live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3WalletPositionChanges(
        new GetHip3WalletPositionChangesRequest
        {
            Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
            Dex = "xyz",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionChangeArray
}
catch (ApiException<GetHip3WalletPositionChangesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3WalletPositionChangesRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletPositionChangesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionChangeArray](src/Xarchive0/Models/ApiResponsePositionChangeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3WalletPositionChangesError](src/Xarchive0/Errors/GetHip3WalletPositionChangesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWalletPositions&gt; GetHip3WalletPositions(GetHip3WalletPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Open positions of one wallet: the latest live snapshot, or the state at `timestamp`. Scope to one dex with `dex` to also get that dex's account summary. An empty result reports `account_seen`. The change log starts October 13, 2025; hourly history starts June 7, 2026 18:00 UTC (later for some dexes); live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3WalletPositions(new GetHip3WalletPositionsRequest
    {
        Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        Dex = "xyz",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWalletPositions
}
catch (ApiException<GetHip3WalletPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3WalletPositionsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletPositions](src/Xarchive0/Models/ApiResponseWalletPositions.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3WalletPositionsError](src/Xarchive0/Errors/GetHip3WalletPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePositionArray&gt; GetHip3WalletPositionsHistory(GetHip3WalletPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly position rows of one wallet in `[start, end)`, one row per open position per committed hour, each with `snapshot_ts`. The change log starts October 13, 2025; hourly history starts June 7, 2026 18:00 UTC (later for some dexes); live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsPositions.GetHip3WalletPositionsHistory(
        new GetHip3WalletPositionsHistoryRequest
        {
            Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
            Dex = "xyz",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionArray
}
catch (ApiException<GetHip3WalletPositionsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3WalletPositionsHistoryRequest](src/Xarchive0/Requests/Hip3BuilderPerpsPositions/GetHip3WalletPositionsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionArray](src/Xarchive0/Models/ApiResponsePositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3WalletPositionsHistoryError](src/Xarchive0/Errors/GetHip3WalletPositionsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsTrades

> Source: [Hip3BuilderPerpsTrades](src/Xarchive0/Api/Hip3BuilderPerpsTrades.cs)

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetHip3RecentTrades(GetHip3RecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the most recent trades for a HIP-3 Builder Perps coin, ordered by timestamp descending. Coverage is symbol-specific; inspect `/v1/symbols` `coverage_by_type.trades` before relying on availability.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsTrades.GetHip3RecentTrades(new GetHip3RecentTradesRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetHip3RecentTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3RecentTradesRequest](src/Xarchive0/Requests/Hip3BuilderPerpsTrades/GetHip3RecentTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3RecentTradesError](src/Xarchive0/Errors/GetHip3RecentTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetHip3Trades(GetHip3TradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical trades (fills) for a HIP-3 Builder Perps coin within a time range. Coverage is symbol-specific; inspect `/v1/symbols` `coverage_by_type.trades` before choosing a time range.

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsTrades.GetHip3Trades(new GetHip3TradesRequest
    {
        Symbol = "km:US500",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetHip3TradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3TradesRequest](src/Xarchive0/Requests/Hip3BuilderPerpsTrades/GetHip3TradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3TradesError](src/Xarchive0/Errors/GetHip3TradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip3BuilderPerpsWallets

> Source: [Hip3BuilderPerpsWallets](src/Xarchive0/Api/Hip3BuilderPerpsWallets.cs)

<details>
<summary><code>Task&lt;ApiResponseWalletClassifyData&gt; ClassifyHip3Wallets(ClassifyHip3WalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return precomputed daily behavioral metrics for active HIP-3 wallets with filtering, sorting, and pagination. Explicit endpoint cost is 10 credits per request, with row-based metering applied to returned wallet count where enabled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsWallets.ClassifyHip3Wallets(new ClassifyHip3WalletsRequest
    {
        Date = DateTimeOffset.Parse("2026-06-16T00:00:00Z"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWalletClassifyData
}
catch (ApiException<ClassifyHip3WalletsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ClassifyHip3WalletsRequest](src/Xarchive0/Requests/Hip3BuilderPerpsWallets/ClassifyHip3WalletsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletClassifyData](src/Xarchive0/Models/ApiResponseWalletClassifyData.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ClassifyHip3WalletsError](src/Xarchive0/Errors/ClassifyHip3WalletsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWalletProfile&gt; GetHip3WalletProfile(GetHip3WalletProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Behavioral metrics for one wallet on HIP-3 markets over the last `hours`: order mix (cancel, fill, IOC, post-only, TP/SL, and trigger ratios), order sizes, cancel speed, fill volume and maker share, fees, realized PnL, liquidations, and TWAP, client order ID, priority gas, and builder usage. Without `coin`, metrics come from daily aggregates: every UTC day that overlaps the window counts in full, and `unique_coins_traded` and `unique_fill_coins` are the largest single-day counts. With `coin`, the window is exact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip3BuilderPerpsWallets.GetHip3WalletProfile(new GetHip3WalletProfileRequest
    {
        Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        Coin = "xyz:XYZ100",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWalletProfile
}
catch (ApiException<GetHip3WalletProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip3WalletProfileRequest](src/Xarchive0/Requests/Hip3BuilderPerpsWallets/GetHip3WalletProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletProfile](src/Xarchive0/Models/ApiResponseWalletProfile.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip3WalletProfileError](src/Xarchive0/Errors/GetHip3WalletProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesCandles

> Source: [Hip4OutcomesCandles](src/Xarchive0/Api/Hip4OutcomesCandles.cs)

<details>
<summary><code>Task&lt;ApiResponseCandleArray&gt; GetHip4Candles(GetHip4CandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Historical OHLCV candle data for a HIP-4 outcome side, aggregated from archived HIP-4 trade data. Coverage begins 2026-05-02 (HIP-4 mainnet launch).

**Note on HIP-4 prices:** HIP-4 prices are implied probabilities (0..1), not USD. `quote_volume` is denominated in USDH (the collateral). The OHLCV shape is identical to perp candles so SDKs work unchanged.

**Available Intervals:** 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesCandles.GetHip4Candles(new GetHip4CandlesRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCandleArray
}
catch (ApiException<GetHip4CandlesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4CandlesRequest](src/Xarchive0/Requests/Hip4OutcomesCandles/GetHip4CandlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCandleArray](src/Xarchive0/Models/ApiResponseCandleArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4CandlesError](src/Xarchive0/Errors/GetHip4CandlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesConvenience

> Source: [Hip4OutcomesConvenience](src/Xarchive0/Api/Hip4OutcomesConvenience.cs)

<details>
<summary><code>Task&lt;ApiResponseCoinFreshness&gt; GetHip4Freshness(GetHip4FreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check when HIP-4 order book, trade, and outcome-side open-interest data was last updated. The shared freshness envelope can describe funding and liquidations for other families; those buckets are omitted for HIP-4 because HIP-4 has no funding dataset or liquidation endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesConvenience.GetHip4Freshness(new GetHip4FreshnessRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinFreshness
}
catch (ApiException<GetHip4FreshnessError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4FreshnessRequest](src/Xarchive0/Requests/Hip4OutcomesConvenience/GetHip4FreshnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinFreshness](src/Xarchive0/Models/ApiResponseCoinFreshness.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4FreshnessError](src/Xarchive0/Errors/GetHip4FreshnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePriceSnapshotArray&gt; GetHip4PriceHistory(GetHip4PriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get mark/mid price history for a HIP-4 outcome side. Lightweight projection of open interest data. Note: `mark_price` for HIP-4 outcomes is an implied probability in [0,1], not a USD price; same field name as perps because Hyperliquid upstream uses `markPx` for both. `oracle_price` is omitted for HIP-4 (outcomes have no oracle feed).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesConvenience.GetHip4PriceHistory(new GetHip4PriceHistoryRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponsePriceSnapshotArray
}
catch (ApiException<GetHip4PriceHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4PriceHistoryRequest](src/Xarchive0/Requests/Hip4OutcomesConvenience/GetHip4PriceHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePriceSnapshotArray](src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4PriceHistoryError](src/Xarchive0/Errors/GetHip4PriceHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCoinSummary&gt; GetHip4Summary(GetHip4SummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a combined market summary for a HIP-4 outcome side: latest mark price (implied probability in [0,1] for HIP-4, NOT USD), mid price, outcome-side open interest, and 24h volume. The shared summary schema retains optional funding, premium, oracle-price, and liquidation fields for compatibility across venue families; those fields are omitted for HIP-4 because they are not applicable. HIP-4 has no funding dataset or liquidation endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesConvenience.GetHip4Summary(new GetHip4SummaryRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinSummary
}
catch (ApiException<GetHip4SummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4SummaryRequest](src/Xarchive0/Requests/Hip4OutcomesConvenience/GetHip4SummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinSummary](src/Xarchive0/Models/ApiResponseCoinSummary.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4SummaryError](src/Xarchive0/Errors/GetHip4SummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesInstruments

> Source: [Hip4OutcomesInstruments](src/Xarchive0/Api/Hip4OutcomesInstruments.cs)

<details>
<summary><code>Task&lt;ApiResponseHip4Outcome&gt; GetHip4Instrument(GetHip4InstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a single HIP-4 per-side instrument by coin id (e.g., `0`, `1`). The `#`-prefixed form (`#0`, `#1`) is also accepted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesInstruments.GetHip4Instrument(new GetHip4InstrumentRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4Outcome
}
catch (ApiException<GetHip4InstrumentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4InstrumentRequest](src/Xarchive0/Requests/Hip4OutcomesInstruments/GetHip4InstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4Outcome](src/Xarchive0/Models/ApiResponseHip4Outcome.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4InstrumentError](src/Xarchive0/Errors/GetHip4InstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseHip4OutcomeArray&gt; ListHip4Instruments(ListHip4InstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all HIP-4 outcome-market per-side instruments (one row per `#N` coin). Each outcome has two sides: side 0 (Yes) and side 1 (No). Coins are `#`-prefixed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesInstruments.ListHip4Instruments(new ListHip4InstrumentsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4OutcomeArray
}
catch (ApiException<ListHip4InstrumentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHip4InstrumentsRequest](src/Xarchive0/Requests/Hip4OutcomesInstruments/ListHip4InstrumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4OutcomeArray](src/Xarchive0/Models/ApiResponseHip4OutcomeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListHip4InstrumentsError](src/Xarchive0/Errors/ListHip4InstrumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesOpenInterest

> Source: [Hip4OutcomesOpenInterest](src/Xarchive0/Api/Hip4OutcomesOpenInterest.cs)

<details>
<summary><code>Task&lt;ApiResponseHip4OpenInterest&gt; GetCurrentHip4OpenInterest(GetCurrentHip4OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest per-side open interest value for a HIP-4 outcome side. Mirrors HIP-3 OI shape plus `outcome_id` and `side` fields. Note: `mark_price` for HIP-4 outcomes is an implied probability in [0,1], not a USD price; same field name as perps because Hyperliquid upstream uses `markPx` for both.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOpenInterest.GetCurrentHip4OpenInterest(
        new GetCurrentHip4OpenInterestRequest { Symbol = "0", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseHip4OpenInterest
}
catch (ApiException<GetCurrentHip4OpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentHip4OpenInterestRequest](src/Xarchive0/Requests/Hip4OutcomesOpenInterest/GetCurrentHip4OpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4OpenInterest](src/Xarchive0/Models/ApiResponseHip4OpenInterest.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentHip4OpenInterestError](src/Xarchive0/Errors/GetCurrentHip4OpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseHip4OpenInterestArray&gt; GetHip4OpenInterest(GetHip4OpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical per-side open interest data for a HIP-4 outcome side. Mirrors HIP-3 OI shape plus `outcome_id` and `side` fields. Display/paired/parity aggregates (sum across both sides, paired-set supply, side-supply parity check) live on `/outcomes/{outcome_id}.aggregated_oi`, NOT on this endpoint. Note: `mark_price` for HIP-4 outcomes is an implied probability in [0,1], not a USD price; same field name as perps because Hyperliquid upstream uses `markPx` for both. Data available from May 2026.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOpenInterest.GetHip4OpenInterest(new GetHip4OpenInterestRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4OpenInterestArray
}
catch (ApiException<GetHip4OpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4OpenInterestRequest](src/Xarchive0/Requests/Hip4OutcomesOpenInterest/GetHip4OpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4OpenInterestArray](src/Xarchive0/Models/ApiResponseHip4OpenInterestArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4OpenInterestError](src/Xarchive0/Errors/GetHip4OpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesOrderBook

> Source: [Hip4OutcomesOrderBook](src/Xarchive0/Api/Hip4OutcomesOrderBook.cs)

<details>
<summary><code>Task&lt;V1HyperliquidHip4OrderbookL4DiffsResponse&gt; GetHip4L4Diffs(GetHip4L4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get per-order diff events for the HIP-4 L4 orderbook. Each diff represents an individual order placement, modification, fill, or cancellation. Diff items may include an optional insert_before field (order ID or null): for a new ALO order granted queue priority, it names the resting order this one is inserted ahead of within its price level. null or absent means tail append. Present on data from 2026-07-21 onward.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrderBook.GetHip4L4Diffs(new GetHip4L4DiffsRequest
    {
        Symbol = "0",
        Start = 1777680000000L,
        End = 1777766400000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip4OrderbookL4DiffsResponse
}
catch (ApiException<GetHip4L4DiffsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4L4DiffsRequest](src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4L4DiffsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip4OrderbookL4DiffsResponse](src/Xarchive0/Models/V1HyperliquidHip4OrderbookL4DiffsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4L4DiffsError](src/Xarchive0/Errors/GetHip4L4DiffsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBookArray&gt; GetHip4L4History(GetHip4L4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical L4 orderbook checkpoint list for a HIP-4 outcome side. Each checkpoint is a full L4 snapshot that can be used as a starting point for replay. The `limit` parameter defaults to 100 and is capped at 1000. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrderBook.GetHip4L4History(new GetHip4L4HistoryRequest
    {
        Symbol = "0",
        Start = 1777680000000L,
        End = 1777766400000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBookArray
}
catch (ApiException<GetHip4L4HistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4L4HistoryRequest](src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4L4HistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBookArray](src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4L4HistoryError](src/Xarchive0/Errors/GetHip4L4HistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBook&gt; GetHip4L4Orderbook(GetHip4L4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the full L4 (individual order-level) orderbook reconstruction for a HIP-4 outcome side. Returns the latest snapshot if no timestamp is provided. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrderBook.GetHip4L4Orderbook(new GetHip4L4OrderbookRequest
    {
        Symbol = "0",
        Timestamp = 1777680000000L,
        Depth = 20L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBook
}
catch (ApiException<GetHip4L4OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4L4OrderbookRequest](src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4L4OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBook](src/Xarchive0/Models/ApiResponseL4OrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4L4OrderbookError](src/Xarchive0/Errors/GetHip4L4OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBook&gt; GetHip4Orderbook(GetHip4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest L2 order book snapshot for a HIP-4 outcome side, or at a specific timestamp. Returns L2 depth with price, size, and order count at each level. Data available from May 2026.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrderBook.GetHip4Orderbook(new GetHip4OrderbookRequest
    {
        Symbol = "0",
        Depth = 20,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBook
}
catch (ApiException<GetHip4OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4OrderbookRequest](src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBook](src/Xarchive0/Models/ApiResponseOrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4OrderbookError](src/Xarchive0/Errors/GetHip4OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBookArray&gt; GetHip4OrderbookHistory(GetHip4OrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical L2 order book snapshots within a time range with cursor pagination. Data available from May 2026.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrderBook.GetHip4OrderbookHistory(new GetHip4OrderbookHistoryRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBookArray
}
catch (ApiException<GetHip4OrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4OrderbookHistoryRequest](src/Xarchive0/Requests/Hip4OutcomesOrderBook/GetHip4OrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBookArray](src/Xarchive0/Models/ApiResponseOrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4OrderbookHistoryError](src/Xarchive0/Errors/GetHip4OrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesOrders

> Source: [Hip4OutcomesOrders](src/Xarchive0/Api/Hip4OutcomesOrders.cs)

<details>
<summary><code>Task&lt;V1HyperliquidHip4OrdersFlowResponse&gt; GetHip4OrderFlow(GetHip4OrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get order flow aggregation for a HIP-4 outcome side, in buckets of `interval` (1m by default). Shows order placement and cancellation rates over time.

**Buckets:** each bucket is labelled by its open time in UTC, and buckets open on multiples of the bucket width since the Unix epoch. A bucket with no order events is omitted. A bucket counts only the events inside `[start, end)`, so when `start` or `end` falls inside a bucket, that first or last bucket is partial; `start` and `end` on bucket opens give whole buckets.

**Pagination:** results are oldest first. When `meta.has_more` is `true`, pass the string `meta.next_cursor` unchanged as `cursor` with the same filters to get the next page. Stop when `meta.has_more` is `false`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrders.GetHip4OrderFlow(new GetHip4OrderFlowRequest
    {
        Symbol = "0",
        Start = 1767225600000L,
        End = 1767225600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip4OrdersFlowResponse
}
catch (ApiException<GetHip4OrderFlowError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4OrderFlowRequest](src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4OrderFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip4OrdersFlowResponse](src/Xarchive0/Models/V1HyperliquidHip4OrdersFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4OrderFlowError](src/Xarchive0/Errors/GetHip4OrderFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidHip4OrdersHistoryResponse&gt; GetHip4OrderHistory(GetHip4OrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get order lifecycle events for a HIP-4 outcome side. Includes order placements, modifications, fills, cancellations, and triggers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrders.GetHip4OrderHistory(new GetHip4OrderHistoryRequest
    {
        Symbol = "0",
        Start = 1767225600000L,
        End = 1767225600000L,
        Status = "filled",
        OrderType = "Limit",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip4OrdersHistoryResponse
}
catch (ApiException<GetHip4OrderHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4OrderHistoryRequest](src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4OrderHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip4OrdersHistoryResponse](src/Xarchive0/Models/V1HyperliquidHip4OrdersHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4OrderHistoryError](src/Xarchive0/Errors/GetHip4OrderHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidHip4OrdersTpslResponse&gt; GetHip4Tpsl(GetHip4TpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get take-profit and stop-loss order events for a HIP-4 outcome side. Shows TP/SL placements, triggers, and cancellations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrders.GetHip4Tpsl(new GetHip4TpslRequest
    {
        Symbol = "0",
        Start = 1767225600000L,
        End = 1767225600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidHip4OrdersTpslResponse
}
catch (ApiException<GetHip4TpslError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4TpslRequest](src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4TpslRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidHip4OrdersTpslResponse](src/Xarchive0/Models/V1HyperliquidHip4OrdersTpslResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4TpslError](src/Xarchive0/Errors/GetHip4TpslError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTwapArray&gt; GetHip4Twap(GetHip4TwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TWAP order status events: `activated`, `waitingForTrigger`, `finished`, `terminated`, `stopped`, and `error`. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one HIP-4 outcome side. HIP-4 TWAP orders placed before capture began were not recorded; history starts at the first captured TWAP. Events are ordered oldest first. Page with `meta.next_cursor` until `meta.has_more` is false. A page never ends partway through a millisecond, so it can hold fewer events than `limit`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrders.GetHip4Twap(new GetHip4TwapRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTwapArray
}
catch (ApiException<GetHip4TwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4TwapRequest](src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4TwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTwapArray](src/Xarchive0/Models/ApiResponseTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4TwapError](src/Xarchive0/Errors/GetHip4TwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTwapArray&gt; GetHip4UserTwap(GetHip4UserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TWAP order status events: `activated`, `waitingForTrigger`, `finished`, `terminated`, `stopped`, and `error`. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one wallet on HIP-4 outcome markets. HIP-4 TWAP orders placed before capture began were not recorded; history starts at the first captured TWAP. Events are ordered oldest first. Page with `meta.next_cursor` until `meta.has_more` is false. A page never ends partway through a millisecond, so it can hold fewer events than `limit`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOrders.GetHip4UserTwap(new GetHip4UserTwapRequest
    {
        User = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTwapArray
}
catch (ApiException<GetHip4UserTwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4UserTwapRequest](src/Xarchive0/Requests/Hip4OutcomesOrders/GetHip4UserTwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTwapArray](src/Xarchive0/Models/ApiResponseTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4UserTwapError](src/Xarchive0/Errors/GetHip4UserTwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesOutcomes

> Source: [Hip4OutcomesOutcomes](src/Xarchive0/Api/Hip4OutcomesOutcomes.cs)

<details>
<summary><code>Task&lt;ApiResponseHip4OutcomeAggregate&gt; GetHip4Outcome(GetHip4OutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a single HIP-4 outcome by `outcome_id`. Response uses `Hip4OutcomeAggregate` WITH `aggregated_oi` populated: latest both-sides OI snapshot including `outcome_display_open_interest_contracts` (sum of side0 + side1), `paired_set_supply_contracts` (paired-set notional), and `side_supply_parity` (whether side0 == side1 within tolerance). Currency is always `USDH`. Data available from May 2026.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOutcomes.GetHip4Outcome(new GetHip4OutcomeRequest
    {
        OutcomeId = 0L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4OutcomeAggregate
}
catch (ApiException<GetHip4OutcomeError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4OutcomeRequest](src/Xarchive0/Requests/Hip4OutcomesOutcomes/GetHip4OutcomeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4OutcomeAggregate](src/Xarchive0/Models/ApiResponseHip4OutcomeAggregate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4OutcomeError](src/Xarchive0/Errors/GetHip4OutcomeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseHip4OutcomeAggregate&gt; GetHip4OutcomeBySlug(GetHip4OutcomeBySlugRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Look up a HIP-4 outcome aggregate by synthesized outcome slug or side slug, for example `btc-above-78213-may-04-0600` or `btc-above-78213-yes-may-04-0600`. Returns the same aggregate shape as `/outcomes/{outcome_id}` with `aggregated_oi` populated when available.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOutcomes.GetHip4OutcomeBySlug(new GetHip4OutcomeBySlugRequest
    {
        Slug = "btc-above-78213-may-04-0600",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4OutcomeAggregate
}
catch (ApiException<GetHip4OutcomeBySlugError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4OutcomeBySlugRequest](src/Xarchive0/Requests/Hip4OutcomesOutcomes/GetHip4OutcomeBySlugRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4OutcomeAggregate](src/Xarchive0/Models/ApiResponseHip4OutcomeAggregate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4OutcomeBySlugError](src/Xarchive0/Errors/GetHip4OutcomeBySlugError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseHip4OutcomeAggregateArray&gt; ListHip4Outcomes(ListHip4OutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List HIP-4 outcome markets (one row per outcome, both sides combined). Optional `is_settled` filter. Cursor pagination. Response uses `Hip4OutcomeAggregate` and OMITS the `aggregated_oi` field. Use `/outcomes/{outcome_id}` to fetch a single outcome with `aggregated_oi` populated. Data available from May 2026.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesOutcomes.ListHip4Outcomes(new ListHip4OutcomesRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4OutcomeAggregateArray
}
catch (ApiException<ListHip4OutcomesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHip4OutcomesRequest](src/Xarchive0/Requests/Hip4OutcomesOutcomes/ListHip4OutcomesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4OutcomeAggregateArray](src/Xarchive0/Models/ApiResponseHip4OutcomeAggregateArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListHip4OutcomesError](src/Xarchive0/Errors/ListHip4OutcomesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesQuestions

> Source: [Hip4OutcomesQuestions](src/Xarchive0/Api/Hip4OutcomesQuestions.cs)

<details>
<summary><code>Task&lt;ApiResponseHip4Question&gt; GetHip4Question(GetHip4QuestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get one HIP-4 question grouping by question ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesQuestions.GetHip4Question(new GetHip4QuestionRequest
    {
        QuestionId = 0L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4Question
}
catch (ApiException<GetHip4QuestionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4QuestionRequest](src/Xarchive0/Requests/Hip4OutcomesQuestions/GetHip4QuestionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4Question](src/Xarchive0/Models/ApiResponseHip4Question.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4QuestionError](src/Xarchive0/Errors/GetHip4QuestionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseHip4QuestionArray&gt; ListHip4Questions(ListHip4QuestionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List HIP-4 question groupings. A question groups one or more binary outcome markets. Use cursor pagination for full crawls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesQuestions.ListHip4Questions(new ListHip4QuestionsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseHip4QuestionArray
}
catch (ApiException<ListHip4QuestionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHip4QuestionsRequest](src/Xarchive0/Requests/Hip4OutcomesQuestions/ListHip4QuestionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseHip4QuestionArray](src/Xarchive0/Models/ApiResponseHip4QuestionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListHip4QuestionsError](src/Xarchive0/Errors/ListHip4QuestionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Hip4OutcomesTrades

> Source: [Hip4OutcomesTrades](src/Xarchive0/Api/Hip4OutcomesTrades.cs)

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetHip4RecentTrades(GetHip4RecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the most recent trades for a HIP-4 outcome side, ordered by timestamp descending. Data available from May 2026.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesTrades.GetHip4RecentTrades(new GetHip4RecentTradesRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetHip4RecentTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4RecentTradesRequest](src/Xarchive0/Requests/Hip4OutcomesTrades/GetHip4RecentTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4RecentTradesError](src/Xarchive0/Errors/GetHip4RecentTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetHip4Trades(GetHip4TradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical trades (fills) for a HIP-4 outcome side within a time range. Data available from May 2026.

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Hip4OutcomesTrades.GetHip4Trades(new GetHip4TradesRequest
    {
        Symbol = "0",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetHip4TradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHip4TradesRequest](src/Xarchive0/Requests/Hip4OutcomesTrades/GetHip4TradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHip4TradesError](src/Xarchive0/Errors/GetHip4TradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidBreadth

> Source: [HyperliquidBreadth](src/Xarchive0/Api/HyperliquidBreadth.cs)

<details>
<summary><code>Task&lt;ApiResponseMaBreadthReadingArray&gt; GetBreadthAboveMa(GetBreadthAboveMaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the share of Hyperliquid core perps above their n-day moving average, bucket by bucket, with the quartiles of how far above or below they are. `n` is required: 5, 20, 50 or 200. Method `ma-breadth/1`: every perp Hyperliquid core has listed is a candidate from its first one-minute candle on. A candidate's price is its last one-minute close before the reading; one with no close in the 24 hours before is excluded as `excluded_stale_price`, which is where a delisted perp is counted. Its average is the mean of its daily closes (each UTC day's last one-minute close, carried through a day without one) over the n UTC days before the reading's day; a younger perp is excluded as `excluded_short_history`. `value_pct` and `distance` are null when nothing is eligible, never 0. `coverage_ratio` depends on n and falls as perps delist: it is not a data-quality measure and is not comparable with breadth above session VWAP. Included with the Build, Pro, Scale and Enterprise plans. A key on another plan receives 403 `forbidden` naming the dataset, the plans that include it and where to upgrade, and is not charged.

**Coverage:** each n starts on its own date: n = 5 from 2025-03-27, n = 20 from 2025-04-11, n = 50 from 2025-05-11 and n = 200 from 2025-10-08, each at 00:00 UTC. A window that ends before its n's start is empty with `meta.coverage_from` and `meta.notice`; a window that straddles it is served from it.

**Buckets:** each bucket carries its last reading, as of its end (`calculated_at`); the bucket still forming carries the reading as of the newest settled minute, about 4 minutes before now. Percentages are never averaged across buckets. Buckets open on UTC epoch boundaries (`1d` is the UTC day).

**Pagination:** a page holds up to `limit` buckets whose open is in `[start, end]`, oldest first. Set both `start` and `end` when paging, because the default window moves with the clock, and pass `meta.next_cursor` back with the other parameters unchanged until `meta.has_more` is `false`. The cursor is opaque and is not a `calculated_at` value.

**Finality:** `is_final` is true once every candle the reading uses is final; such a reading changes only if those candles are rebuilt.

**Credits:** 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidBreadth.GetBreadthAboveMa(new GetBreadthAboveMaRequest
    {
        N = NVariantBhuskm.Value5,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMaBreadthReadingArray
}
catch (ApiException<GetBreadthAboveMaError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBreadthAboveMaRequest](src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveMaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMaBreadthReadingArray](src/Xarchive0/Models/ApiResponseMaBreadthReadingArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetBreadthAboveMaError](src/Xarchive0/Errors/GetBreadthAboveMaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMaBreadthReading&gt; GetBreadthAboveMaCurrent(GetBreadthAboveMaCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the newest one-minute reading of the share of Hyperliquid core perps above their n-day moving average, as of the newest settled minute, about 4 minutes before now. It takes `n` only and answers 400 `invalid_parameter` for any window parameter; use the history route for a window. `n` is required: 5, 20, 50 or 200. Method `ma-breadth/1`: every perp Hyperliquid core has listed is a candidate from its first one-minute candle on. A candidate's price is its last one-minute close before the reading; one with no close in the 24 hours before is excluded as `excluded_stale_price`, which is where a delisted perp is counted. Its average is the mean of its daily closes (each UTC day's last one-minute close, carried through a day without one) over the n UTC days before the reading's day; a younger perp is excluded as `excluded_short_history`. `value_pct` and `distance` are null when nothing is eligible, never 0. `coverage_ratio` depends on n and falls as perps delist: it is not a data-quality measure and is not comparable with breadth above session VWAP. Included with the Build, Pro, Scale and Enterprise plans. A key on another plan receives 403 `forbidden` naming the dataset, the plans that include it and where to upgrade, and is not charged.

**Coverage:** each n starts on its own date: n = 5 from 2025-03-27, n = 20 from 2025-04-11, n = 50 from 2025-05-11 and n = 200 from 2025-10-08, each at 00:00 UTC.

**Credits:** 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidBreadth.GetBreadthAboveMaCurrent(new GetBreadthAboveMaCurrentRequest
    {
        N = NVariantBhuskm.Value5,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMaBreadthReading
}
catch (ApiException<GetBreadthAboveMaCurrentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBreadthAboveMaCurrentRequest](src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveMaCurrentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMaBreadthReading](src/Xarchive0/Models/ApiResponseMaBreadthReading.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetBreadthAboveMaCurrentError](src/Xarchive0/Errors/GetBreadthAboveMaCurrentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseBreadthSnapshotArray&gt; GetBreadthAboveVwap(GetBreadthAboveVwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical aggregate Hyperliquid core perpetual breadth snapshots. Each row reports the percentage of eligible instruments above their current UTC-session VWAP and its auditable counts. Eligibility excludes instruments with no session volume or a last completed candle older than 5 minutes. Coverage reflects per-instrument eligibility at the calculation cutoff. `start` and `end` are Unix timestamps in milliseconds. If omitted, `start` defaults independently to now minus 24 hours and `end` defaults to now; the start default is not derived from a supplied `end`. The optional `interval` downsamples by selecting the last stored snapshot in each bucket; percentages are never averaged because the denominator can vary. The optional `cursor` is an epoch-millisecond timestamp from `meta.next_cursor` and is exclusive. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. `calculated_at` is the UTC cutoff used to calculate each validated snapshot, not a source-freshness guarantee. Core history begins 2026-08-24; values before 2026-08-31 13:43 UTC were recomputed from canonical settled candles with a point-in-time registry, not synthesized. `counts.candidates` is the cumulative candidate universe considered at each cutoff, not a fixed inventory and not guaranteed to increase monotonically in historical data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidBreadth.GetBreadthAboveVwap(new GetBreadthAboveVwapRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseBreadthSnapshotArray
}
catch (ApiException<GetBreadthAboveVwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBreadthAboveVwapRequest](src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveVwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseBreadthSnapshotArray](src/Xarchive0/Models/ApiResponseBreadthSnapshotArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetBreadthAboveVwapError](src/Xarchive0/Errors/GetBreadthAboveVwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseBreadthSnapshot&gt; GetBreadthAboveVwapCurrent(GetBreadthAboveVwapCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest validated aggregate percentage of eligible Hyperliquid core perpetual instruments trading above their current UTC-session VWAP. Each instrument contributes one vote; VWAP uses candle quote volume divided by base volume and compares the last completed 1-minute candle close. The session resets at 00:00 UTC. Instruments with no session volume or a last completed candle older than 5 minutes are excluded. Coverage reflects per-instrument eligibility at the calculation cutoff. `value_pct` is null when no instruments are eligible, never 0. Core perpetual responses always return empty `namespaces` maps; this route is aggregate-only and does not expose per-symbol VWAPs. Validated snapshots are stored every minute when the calculation passes its invariants; failed or invalid calculations do not create a row. `calculated_at` is the UTC cutoff used to calculate the validated snapshot, not a source-freshness guarantee. Core history begins 2026-08-24; values before 2026-08-31 13:43 UTC were recomputed from canonical settled candles with a point-in-time registry, not synthesized.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidBreadth.GetBreadthAboveVwapCurrent(new GetBreadthAboveVwapCurrentRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseBreadthSnapshot
}
catch (ApiException<GetBreadthAboveVwapCurrentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBreadthAboveVwapCurrentRequest](src/Xarchive0/Requests/HyperliquidBreadth/GetBreadthAboveVwapCurrentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseBreadthSnapshot](src/Xarchive0/Models/ApiResponseBreadthSnapshot.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetBreadthAboveVwapCurrentError](src/Xarchive0/Errors/GetBreadthAboveVwapCurrentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidCandles

> Source: [HyperliquidCandles](src/Xarchive0/Api/HyperliquidCandles.cs)

<details>
<summary><code>Task&lt;ApiResponseCandleArray&gt; GetHyperliquidCandles(GetHyperliquidCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical OHLCV candle data. Data available from March 2025.

**Available Intervals:** 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidCandles.GetHyperliquidCandles(new GetHyperliquidCandlesRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCandleArray
}
catch (ApiException<GetHyperliquidCandlesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidCandlesRequest](src/Xarchive0/Requests/HyperliquidCandles/GetHyperliquidCandlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCandleArray](src/Xarchive0/Models/ApiResponseCandleArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidCandlesError](src/Xarchive0/Errors/GetHyperliquidCandlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidConvenience

> Source: [HyperliquidConvenience](src/Xarchive0/Api/HyperliquidConvenience.cs)

<details>
<summary><code>Task&lt;ApiResponseCvdBucketArray&gt; GetHyperliquidCvd(GetHyperliquidCvdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get cumulative volume delta buckets for a Hyperliquid core symbol: taker buy and sell notional per bucket, their difference, and a running total. Intervals of 1h and longer roll up hourly totals; 1m, 5m, 15m and 30m are summed from taker fills. Live responses currently meter this route at 1 credit per request. Use `start`, `end`, and `interval` to bound the returned window.

**Buckets:** each bucket is labelled by its open time in UTC and is omitted when it holds no trades. 4h, 1d and 1w buckets open on UTC epoch boundaries, so 1w buckets open on Thursdays. Below 1h, a bucket is returned when it opens inside `[start, end]`, and it always covers its full interval. From 1h up, each bucket sums the hours that open inside `[start, end]`, so at 4h, 1d and 1w the first and last buckets of a window can be partial.

**Pagination:** a page holds up to `limit` buckets (default 500, max 10000). While more buckets may follow inside `[start, end]`, `meta.next_cursor` is set: pass it back as `cursor` with `start`, `end` and `interval` unchanged, and stop when it is absent. Below 1h a page can hold fewer than `limit` buckets and still carry a cursor, so stop on the cursor, not on a short page. At the default `limit`, a window of up to 500 buckets is always one page. Without `start` or `cursor`, the response is the newest `limit` buckets of the 24 hours before `end` (or before now, when `end` is later), with no cursor.

**Running total:** `cumulative_delta` is a running total of `delta` from the first bucket of each response, so it restarts on every page. To join pages, rebuild it from `delta`. A response that is one page of several says so in `meta.notice`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidConvenience.GetHyperliquidCvd(new GetHyperliquidCvdRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCvdBucketArray
}
catch (ApiException<GetHyperliquidCvdError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidCvdRequest](src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidCvdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCvdBucketArray](src/Xarchive0/Models/ApiResponseCvdBucketArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidCvdError](src/Xarchive0/Errors/GetHyperliquidCvdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCoinFreshness&gt; GetHyperliquidFreshness(GetHyperliquidFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check when data was last updated for each data type for a specific coin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidConvenience.GetHyperliquidFreshness(new GetHyperliquidFreshnessRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinFreshness
}
catch (ApiException<GetHyperliquidFreshnessError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidFreshnessRequest](src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidFreshnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinFreshness](src/Xarchive0/Models/ApiResponseCoinFreshness.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidFreshnessError](src/Xarchive0/Errors/GetHyperliquidFreshnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLiquidationVolumeArray&gt; GetHyperliquidLiquidationVolume(GetHyperliquidLiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get pre-aggregated liquidation volumes in time-bucketed intervals. Returns total, long, and short USD volumes with counts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidConvenience.GetHyperliquidLiquidationVolume(
        new GetHyperliquidLiquidationVolumeRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseLiquidationVolumeArray
}
catch (ApiException<GetHyperliquidLiquidationVolumeError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidLiquidationVolumeRequest](src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidLiquidationVolumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationVolumeArray](src/Xarchive0/Models/ApiResponseLiquidationVolumeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidLiquidationVolumeError](src/Xarchive0/Errors/GetHyperliquidLiquidationVolumeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePriceSnapshotArray&gt; GetHyperliquidPriceHistory(GetHyperliquidPriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get mark/oracle price history. Lightweight projection of open interest data returning only price fields.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidConvenience.GetHyperliquidPriceHistory(new GetHyperliquidPriceHistoryRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponsePriceSnapshotArray
}
catch (ApiException<GetHyperliquidPriceHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidPriceHistoryRequest](src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidPriceHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePriceSnapshotArray](src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidPriceHistoryError](src/Xarchive0/Errors/GetHyperliquidPriceHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCoinSummary&gt; GetHyperliquidSummary(GetHyperliquidSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a combined market summary including price, funding, OI, volume, and liquidation data in a single call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidConvenience.GetHyperliquidSummary(new GetHyperliquidSummaryRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinSummary
}
catch (ApiException<GetHyperliquidSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSummaryRequest](src/Xarchive0/Requests/HyperliquidConvenience/GetHyperliquidSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinSummary](src/Xarchive0/Models/ApiResponseCoinSummary.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSummaryError](src/Xarchive0/Errors/GetHyperliquidSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidFullDepthL2OrderBook

> Source: [HyperliquidFullDepthL2OrderBook](src/Xarchive0/Api/HyperliquidFullDepthL2OrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseL2OrderBookDiffArray&gt; GetHyperliquidFullDepthL2Diffs(GetHyperliquidFullDepthL2DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get tick-level aggregate L2 diffs derived from L4 deltas for Hyperliquid.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidFullDepthL2OrderBook.GetHyperliquidFullDepthL2Diffs(
        new GetHyperliquidFullDepthL2DiffsRequest
        {
            Symbol = "BTC",
            Start = 1767225600000L,
            End = 1767229200000L,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseL2OrderBookDiffArray
}
catch (ApiException<GetHyperliquidFullDepthL2DiffsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidFullDepthL2DiffsRequest](src/Xarchive0/Requests/HyperliquidFullDepthL2OrderBook/GetHyperliquidFullDepthL2DiffsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL2OrderBookDiffArray](src/Xarchive0/Models/ApiResponseL2OrderBookDiffArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidFullDepthL2DiffsError](src/Xarchive0/Errors/GetHyperliquidFullDepthL2DiffsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFullDepthL2OrderBookArray&gt; GetHyperliquidFullDepthL2History(GetHyperliquidFullDepthL2HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get paginated full-depth L2 checkpoint snapshots derived from L4 data for Hyperliquid from April 1, 2026 01:09 UTC onward. The route returns full checkpoint depth; it does not currently accept a per-request depth override.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidFullDepthL2OrderBook.GetHyperliquidFullDepthL2History(
        new GetHyperliquidFullDepthL2HistoryRequest
        {
            Symbol = "BTC",
            Start = 1767225600000L,
            End = 1767229200000L,
            Depth = 200,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseFullDepthL2OrderBookArray
}
catch (ApiException<GetHyperliquidFullDepthL2HistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidFullDepthL2HistoryRequest](src/Xarchive0/Requests/HyperliquidFullDepthL2OrderBook/GetHyperliquidFullDepthL2HistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFullDepthL2OrderBookArray](src/Xarchive0/Models/ApiResponseFullDepthL2OrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidFullDepthL2HistoryError](src/Xarchive0/Errors/GetHyperliquidFullDepthL2HistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFullDepthL2OrderBook&gt; GetHyperliquidFullDepthL2Orderbook(GetHyperliquidFullDepthL2OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a full-depth aggregated L2 order book snapshot derived from L4 data for Hyperliquid. Use this route when you need full-depth aggregated L2 from April 1, 2026 01:09 UTC onward. The native /orderbook route remains capped at 20 venue-native levels.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidFullDepthL2OrderBook.GetHyperliquidFullDepthL2Orderbook(
        new GetHyperliquidFullDepthL2OrderbookRequest
        {
            Symbol = "BTC",
            Timestamp = 1767225600000L,
            Depth = 200,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseFullDepthL2OrderBook
}
catch (ApiException<GetHyperliquidFullDepthL2OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidFullDepthL2OrderbookRequest](src/Xarchive0/Requests/HyperliquidFullDepthL2OrderBook/GetHyperliquidFullDepthL2OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFullDepthL2OrderBook](src/Xarchive0/Models/ApiResponseFullDepthL2OrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidFullDepthL2OrderbookError](src/Xarchive0/Errors/GetHyperliquidFullDepthL2OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidFunding

> Source: [HyperliquidFunding](src/Xarchive0/Api/HyperliquidFunding.cs)

<details>
<summary><code>Task&lt;ApiResponseFundingRate&gt; GetCurrentHyperliquidFunding(GetCurrentHyperliquidFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest funding rate for a coin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidFunding.GetCurrentHyperliquidFunding(new GetCurrentHyperliquidFundingRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRate
}
catch (ApiException<GetCurrentHyperliquidFundingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentHyperliquidFundingRequest](src/Xarchive0/Requests/HyperliquidFunding/GetCurrentHyperliquidFundingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRate](src/Xarchive0/Models/ApiResponseFundingRate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentHyperliquidFundingError](src/Xarchive0/Errors/GetCurrentHyperliquidFundingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFundingRateArray&gt; GetHyperliquidFundingHistory(GetHyperliquidFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical funding rates. Hyperliquid settles funding every hour. Data available from May 2023.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidFunding.GetHyperliquidFundingHistory(new GetHyperliquidFundingHistoryRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRateArray
}
catch (ApiException<GetHyperliquidFundingHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidFundingHistoryRequest](src/Xarchive0/Requests/HyperliquidFunding/GetHyperliquidFundingHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRateArray](src/Xarchive0/Models/ApiResponseFundingRateArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidFundingHistoryError](src/Xarchive0/Errors/GetHyperliquidFundingHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidInstruments

> Source: [HyperliquidInstruments](src/Xarchive0/Api/HyperliquidInstruments.cs)

<details>
<summary><code>Task&lt;ApiResponseInstrument&gt; GetHyperliquidInstrument(GetHyperliquidInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details for a specific Hyperliquid trading instrument.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidInstruments.GetHyperliquidInstrument(new GetHyperliquidInstrumentRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseInstrument
}
catch (ApiException<GetHyperliquidInstrumentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidInstrumentRequest](src/Xarchive0/Requests/HyperliquidInstruments/GetHyperliquidInstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseInstrument](src/Xarchive0/Models/ApiResponseInstrument.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidInstrumentError](src/Xarchive0/Errors/GetHyperliquidInstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseInstrumentArray&gt; ListHyperliquidInstruments(ListHyperliquidInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get all available Hyperliquid trading instruments with their specifications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidInstruments.ListHyperliquidInstruments(new ListHyperliquidInstrumentsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseInstrumentArray
}
catch (ApiException<ListHyperliquidInstrumentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHyperliquidInstrumentsRequest](src/Xarchive0/Requests/HyperliquidInstruments/ListHyperliquidInstrumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseInstrumentArray](src/Xarchive0/Models/ApiResponseInstrumentArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListHyperliquidInstrumentsError](src/Xarchive0/Errors/ListHyperliquidInstrumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidL4OrderBook

> Source: [HyperliquidL4OrderBook](src/Xarchive0/Api/HyperliquidL4OrderBook.cs)

<details>
<summary><code>Task&lt;V1HyperliquidOrderbookL4DiffsResponse&gt; GetHyperliquidL4Diffs(GetHyperliquidL4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get per-order diff events for the L4 orderbook. Each diff represents an individual order placement, modification, fill, or cancellation. Diff items may include an optional insert_before field (order ID or null): for a new ALO order granted queue priority, it names the resting order this one is inserted ahead of within its price level. null or absent means tail append. Present on data from 2026-07-21 onward.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidL4OrderBook.GetHyperliquidL4Diffs(new GetHyperliquidL4DiffsRequest
    {
        Symbol = "BTC",
        Start = 1767225600000L,
        End = 1767312000000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidOrderbookL4DiffsResponse
}
catch (ApiException<GetHyperliquidL4DiffsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidL4DiffsRequest](src/Xarchive0/Requests/HyperliquidL4OrderBook/GetHyperliquidL4DiffsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidOrderbookL4DiffsResponse](src/Xarchive0/Models/V1HyperliquidOrderbookL4DiffsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidL4DiffsError](src/Xarchive0/Errors/GetHyperliquidL4DiffsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBookArray&gt; GetHyperliquidL4History(GetHyperliquidL4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical L4 orderbook checkpoint list. Each checkpoint is a full L4 snapshot that can be used as a starting point for replay. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidL4OrderBook.GetHyperliquidL4History(new GetHyperliquidL4HistoryRequest
    {
        Symbol = "BTC",
        Start = 1767225600000L,
        End = 1767312000000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBookArray
}
catch (ApiException<GetHyperliquidL4HistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidL4HistoryRequest](src/Xarchive0/Requests/HyperliquidL4OrderBook/GetHyperliquidL4HistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBookArray](src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidL4HistoryError](src/Xarchive0/Errors/GetHyperliquidL4HistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBook&gt; GetHyperliquidL4Orderbook(GetHyperliquidL4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the all-level L4 (individual order-level) orderbook reconstruction for a symbol. Shows resting orders across all served levels with price, size, and order ID. Returns the latest snapshot if no timestamp is provided. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidL4OrderBook.GetHyperliquidL4Orderbook(new GetHyperliquidL4OrderbookRequest
    {
        Symbol = "BTC",
        Timestamp = 1767225600000L,
        Depth = 20L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBook
}
catch (ApiException<GetHyperliquidL4OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidL4OrderbookRequest](src/Xarchive0/Requests/HyperliquidL4OrderBook/GetHyperliquidL4OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBook](src/Xarchive0/Models/ApiResponseL4OrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidL4OrderbookError](src/Xarchive0/Errors/GetHyperliquidL4OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidLiquidations

> Source: [HyperliquidLiquidations](src/Xarchive0/Api/HyperliquidLiquidations.cs)

<details>
<summary><code>Task&lt;ApiResponseLiquidationLevels&gt; GetHyperliquidLiquidationLevels(GetHyperliquidLiquidationLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Projected forced-liquidation levels computed from clearinghouse positions and margin state, aggregated into price buckets around the snapshot mark price. Snapshots are computed roughly every 5 minutes; the response's snapshot_ts identifies the snapshot served. Historical snapshots are retained from 2026-07-27: use the at parameter for a point-in-time read, or the /history variant to enumerate snapshots with cursor pagination. Available on every plan; the endpoint carries a premium per-request credit cost. Note: before 2026-07-23 this path served a pending trigger-order map; that data now lives at /orders/{symbol}/trigger-levels.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidLiquidations.GetHyperliquidLiquidationLevels(
        new GetHyperliquidLiquidationLevelsRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseLiquidationLevels
}
catch (ApiException<GetHyperliquidLiquidationLevelsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidLiquidationLevelsRequest](src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationLevelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationLevels](src/Xarchive0/Models/ApiResponseLiquidationLevels.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidLiquidationLevelsError](src/Xarchive0/Errors/GetHyperliquidLiquidationLevelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLiquidationLevelsHistory&gt; GetHyperliquidLiquidationLevelsHistory(GetHyperliquidLiquidationLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Historical liquidation-levels snapshots (about every 5 minutes, retained from 2026-07-27), ascending by `snapshot_ts`. Cursor pagination: pass `start`/`end`/`limit` and follow `meta.next_cursor` as the `cursor` parameter. `summary=true` omits only `levels` while retaining `snapshot_ts`, `block_number`, `mid_price`, `total_long`, `total_short`, and `flagged_notional`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidLiquidations.GetHyperliquidLiquidationLevelsHistory(
        new GetHyperliquidLiquidationLevelsHistoryRequest
        {
            Symbol = "BTC",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseLiquidationLevelsHistory
}
catch (ApiException<GetHyperliquidLiquidationLevelsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidLiquidationLevelsHistoryRequest](src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationLevelsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationLevelsHistory](src/Xarchive0/Models/ApiResponseLiquidationLevelsHistory.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidLiquidationLevelsHistoryError](src/Xarchive0/Errors/GetHyperliquidLiquidationLevelsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLiquidationArray&gt; GetHyperliquidLiquidations(GetHyperliquidLiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical liquidation events for a coin. Served from December 22, 2025; older rows exist but are not served.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidLiquidations.GetHyperliquidLiquidations(new GetHyperliquidLiquidationsRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLiquidationArray
}
catch (ApiException<GetHyperliquidLiquidationsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidLiquidationsRequest](src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationArray](src/Xarchive0/Models/ApiResponseLiquidationArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidLiquidationsError](src/Xarchive0/Errors/GetHyperliquidLiquidationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLiquidationArray&gt; GetHyperliquidLiquidationsByUser(GetHyperliquidLiquidationsByUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical liquidation events for a specific user address. Returns liquidations where the user was the liquidated party. Served from December 22, 2025; older rows exist but are not served.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidLiquidations.GetHyperliquidLiquidationsByUser(
        new GetHyperliquidLiquidationsByUserRequest
        {
            User = "0x84eec0068b37919cc8f13d7454073ac167374cc0",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseLiquidationArray
}
catch (ApiException<GetHyperliquidLiquidationsByUserError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidLiquidationsByUserRequest](src/Xarchive0/Requests/HyperliquidLiquidations/GetHyperliquidLiquidationsByUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLiquidationArray](src/Xarchive0/Models/ApiResponseLiquidationArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidLiquidationsByUserError](src/Xarchive0/Errors/GetHyperliquidLiquidationsByUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidOpenInterest

> Source: [HyperliquidOpenInterest](src/Xarchive0/Api/HyperliquidOpenInterest.cs)

<details>
<summary><code>Task&lt;ApiResponseOpenInterest&gt; GetCurrentHyperliquidOpenInterest(GetCurrentHyperliquidOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest open interest value and market context.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOpenInterest.GetCurrentHyperliquidOpenInterest(
        new GetCurrentHyperliquidOpenInterestRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseOpenInterest
}
catch (ApiException<GetCurrentHyperliquidOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentHyperliquidOpenInterestRequest](src/Xarchive0/Requests/HyperliquidOpenInterest/GetCurrentHyperliquidOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterest](src/Xarchive0/Models/ApiResponseOpenInterest.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentHyperliquidOpenInterestError](src/Xarchive0/Errors/GetCurrentHyperliquidOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOpenInterestArray&gt; GetHyperliquidOpenInterest(GetHyperliquidOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical open interest data with associated market context (mark price, oracle price, volume, etc.). Data available from May 2023.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOpenInterest.GetHyperliquidOpenInterest(new GetHyperliquidOpenInterestRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOpenInterestArray
}
catch (ApiException<GetHyperliquidOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidOpenInterestRequest](src/Xarchive0/Requests/HyperliquidOpenInterest/GetHyperliquidOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterestArray](src/Xarchive0/Models/ApiResponseOpenInterestArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidOpenInterestError](src/Xarchive0/Errors/GetHyperliquidOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidOrderBook

> Source: [HyperliquidOrderBook](src/Xarchive0/Api/HyperliquidOrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseOrderBook&gt; GetHyperliquidOrderbook(GetHyperliquidOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest venue-native Hyperliquid L2 order book snapshot, or a snapshot at a specific timestamp. This native route is capped at the 20 price levels per side provided by Hyperliquid source snapshots. Use `/v1/hyperliquid/orderbook/{symbol}/l2` for full-depth aggregated L2 derived from L4.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrderBook.GetHyperliquidOrderbook(new GetHyperliquidOrderbookRequest
    {
        Symbol = "BTC",
        Timestamp = 1704067200000L,
        Depth = 20,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBook
}
catch (ApiException<GetHyperliquidOrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidOrderbookRequest](src/Xarchive0/Requests/HyperliquidOrderBook/GetHyperliquidOrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBook](src/Xarchive0/Models/ApiResponseOrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidOrderbookError](src/Xarchive0/Errors/GetHyperliquidOrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBookArray&gt; GetHyperliquidOrderbookHistory(GetHyperliquidOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical venue-native Hyperliquid L2 order book snapshots within a time range. Historical windows use `start` and `end` Unix-millisecond query parameters. This native route is capped at 20 price levels per side; use `/v1/hyperliquid/orderbook/{symbol}/l2/history` for full-depth checkpoint history derived from L4.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrderBook.GetHyperliquidOrderbookHistory(
        new GetHyperliquidOrderbookHistoryRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseOrderBookArray
}
catch (ApiException<GetHyperliquidOrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidOrderbookHistoryRequest](src/Xarchive0/Requests/HyperliquidOrderBook/GetHyperliquidOrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBookArray](src/Xarchive0/Models/ApiResponseOrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidOrderbookHistoryError](src/Xarchive0/Errors/GetHyperliquidOrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidOrders

> Source: [HyperliquidOrders](src/Xarchive0/Api/HyperliquidOrders.cs)

<details>
<summary><code>Task&lt;V1HyperliquidOrdersFlowResponse&gt; GetHyperliquidOrderFlow(GetHyperliquidOrderFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get order flow aggregation for a symbol, in buckets of `interval` (1m by default). Shows order placement and cancellation rates over time.

**Buckets:** each bucket is labelled by its open time in UTC, and buckets open on multiples of the bucket width since the Unix epoch. A bucket with no order events is omitted. A bucket counts only the events inside `[start, end)`, so when `start` or `end` falls inside a bucket, that first or last bucket is partial; `start` and `end` on bucket opens give whole buckets.

**Pagination:** results are oldest first. When `meta.has_more` is `true`, pass the string `meta.next_cursor` unchanged as `cursor` with the same filters to get the next page. Stop when `meta.has_more` is `false`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrders.GetHyperliquidOrderFlow(new GetHyperliquidOrderFlowRequest
    {
        Symbol = "BTC",
        Start = 1767225600000L,
        End = 1767225600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidOrdersFlowResponse
}
catch (ApiException<GetHyperliquidOrderFlowError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidOrderFlowRequest](src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidOrderFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidOrdersFlowResponse](src/Xarchive0/Models/V1HyperliquidOrdersFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidOrderFlowError](src/Xarchive0/Errors/GetHyperliquidOrderFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidOrdersHistoryResponse&gt; GetHyperliquidOrderHistory(GetHyperliquidOrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get order lifecycle events for a symbol. Includes order placements, modifications, fills, cancellations, and triggers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrders.GetHyperliquidOrderHistory(new GetHyperliquidOrderHistoryRequest
    {
        Symbol = "BTC",
        Start = 1767225600000L,
        End = 1767225600000L,
        Status = "filled",
        OrderType = "Limit",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidOrdersHistoryResponse
}
catch (ApiException<GetHyperliquidOrderHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidOrderHistoryRequest](src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidOrderHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidOrdersHistoryResponse](src/Xarchive0/Models/V1HyperliquidOrdersHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidOrderHistoryError](src/Xarchive0/Errors/GetHyperliquidOrderHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidOrdersTpslResponse&gt; GetHyperliquidTpsl(GetHyperliquidTpslRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get take-profit and stop-loss order events for a symbol. Shows TP/SL placements, triggers, and cancellations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrders.GetHyperliquidTpsl(new GetHyperliquidTpslRequest
    {
        Symbol = "BTC",
        Start = 1767225600000L,
        End = 1767225600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidOrdersTpslResponse
}
catch (ApiException<GetHyperliquidTpslError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidTpslRequest](src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTpslRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidOrdersTpslResponse](src/Xarchive0/Models/V1HyperliquidOrdersTpslResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidTpslError](src/Xarchive0/Errors/GetHyperliquidTpslError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTriggerLevels&gt; GetHyperliquidTriggerLevels(GetHyperliquidTriggerLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Currently pending stop-loss and take-profit trigger orders grouped into price buckets near the current mid/mark price. These are voluntary trigger orders, not projected forced liquidations; for forced-liquidation levels use /liquidations/{symbol}/levels. Current-state map: `as_of` is the block time of the newest trigger-order event it reflects and `as_of_block` the last block it reflects, both `null` when unknown. Historical snapshots (15-minute cadence, retained from 2026-07-27) are at the /history variant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrders.GetHyperliquidTriggerLevels(new GetHyperliquidTriggerLevelsRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTriggerLevels
}
catch (ApiException<GetHyperliquidTriggerLevelsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidTriggerLevelsRequest](src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTriggerLevelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTriggerLevels](src/Xarchive0/Models/ApiResponseTriggerLevels.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidTriggerLevelsError](src/Xarchive0/Errors/GetHyperliquidTriggerLevelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTriggerLevelsHistory&gt; GetHyperliquidTriggerLevelsHistory(GetHyperliquidTriggerLevelsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Historical trigger-levels snapshots (15-minute cadence, retained from 2026-07-27), ascending by snapshot_ts. Cursor pagination: pass start/end/limit and follow meta.next_cursor as the cursor parameter. summary=true lists snapshots cheaply without histograms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrders.GetHyperliquidTriggerLevelsHistory(
        new GetHyperliquidTriggerLevelsHistoryRequest
        {
            Symbol = "BTC",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseTriggerLevelsHistory
}
catch (ApiException<GetHyperliquidTriggerLevelsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidTriggerLevelsHistoryRequest](src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTriggerLevelsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTriggerLevelsHistory](src/Xarchive0/Models/ApiResponseTriggerLevelsHistory.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidTriggerLevelsHistoryError](src/Xarchive0/Errors/GetHyperliquidTriggerLevelsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTwapArray&gt; GetHyperliquidTwap(GetHyperliquidTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TWAP order status events: `activated`, `waitingForTrigger`, `finished`, `terminated`, `stopped`, and `error`. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one Hyperliquid perpetual market. History starts June 17, 2026 18:00 UTC; a window that ends before then returns an empty page with `meta.coverage_from` and `meta.notice`. Events are ordered oldest first. Page with `meta.next_cursor` until `meta.has_more` is false. A page never ends partway through a millisecond, so it can hold fewer events than `limit`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrders.GetHyperliquidTwap(new GetHyperliquidTwapRequest
    {
        Symbol = "HYPE",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTwapArray
}
catch (ApiException<GetHyperliquidTwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidTwapRequest](src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidTwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTwapArray](src/Xarchive0/Models/ApiResponseTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidTwapError](src/Xarchive0/Errors/GetHyperliquidTwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTwapArray&gt; GetHyperliquidUserTwap(GetHyperliquidUserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TWAP order status events: `activated`, `waitingForTrigger`, `finished`, `terminated`, `stopped`, and `error`. Each event carries the TWAP size, executed size and notional, duration, and trigger settings. This route returns the events of one wallet on Hyperliquid perpetuals. History starts June 17, 2026 18:00 UTC. Events are ordered oldest first. Page with `meta.next_cursor` until `meta.has_more` is false. A page never ends partway through a millisecond, so it can hold fewer events than `limit`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidOrders.GetHyperliquidUserTwap(new GetHyperliquidUserTwapRequest
    {
        User = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTwapArray
}
catch (ApiException<GetHyperliquidUserTwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidUserTwapRequest](src/Xarchive0/Requests/HyperliquidOrders/GetHyperliquidUserTwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTwapArray](src/Xarchive0/Models/ApiResponseTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidUserTwapError](src/Xarchive0/Errors/GetHyperliquidUserTwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidPositions

> Source: [HyperliquidPositions](src/Xarchive0/Api/HyperliquidPositions.cs)

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetHyperliquidAllPositions(GetHyperliquidAllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position across all markets at one committed hourly snapshot (default: the latest), for bulk loading. Each row carries `snapshot_ts`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidAllPositions(new GetHyperliquidAllPositionsRequest
    {
        Hour = 1789999200000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetHyperliquidAllPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidAllPositionsRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidAllPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidAllPositionsError](src/Xarchive0/Errors/GetHyperliquidAllPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetHyperliquidMarketPositions(GetHyperliquidMarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position in one market at the latest live snapshot, or at the committed hourly snapshot `hour`, sorted by position value, largest first. The first page carries `meta.totals` over the whole filtered set. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidMarketPositions(
        new GetHyperliquidMarketPositionsRequest
        {
            Symbol = "BTC",
            Hour = 1789999200000L,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetHyperliquidMarketPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidMarketPositionsRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidMarketPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidMarketPositionsError](src/Xarchive0/Errors/GetHyperliquidMarketPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionsSummaryArray&gt; GetHyperliquidMarketPositionsSummary(GetHyperliquidMarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Long and short counts, sizes, values, average entries, and top-10 concentration for one market. Without `start` and `end`, one point at the latest live snapshot; with them, one point per committed hour in `[start, end)`, at most 168 hours per page. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidMarketPositionsSummary(
        new GetHyperliquidMarketPositionsSummaryRequest
        {
            Symbol = "BTC",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseMarketPositionsSummaryArray
}
catch (ApiException<GetHyperliquidMarketPositionsSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidMarketPositionsSummaryRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidMarketPositionsSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionsSummaryArray](src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidMarketPositionsSummaryError](src/Xarchive0/Errors/GetHyperliquidMarketPositionsSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetHyperliquidWalletAccount(GetHyperliquidWalletAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clearinghouse account summary of one wallet at the latest live snapshot: account value, margin used, and position totals. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidWalletAccount(new GetHyperliquidWalletAccountRequest
    {
        Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetHyperliquidWalletAccountError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidWalletAccountRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidWalletAccountError](src/Xarchive0/Errors/GetHyperliquidWalletAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetHyperliquidWalletAccountHistory(GetHyperliquidWalletAccountHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly account summaries of one wallet in `[start, end)`, each with `snapshot_ts`. Takes no `symbol` filter. Hourly history starts June 7, 2026 18:00 UTC. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidWalletAccountHistory(
        new GetHyperliquidWalletAccountHistoryRequest
        {
            Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetHyperliquidWalletAccountHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidWalletAccountHistoryRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletAccountHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidWalletAccountHistoryError](src/Xarchive0/Errors/GetHyperliquidWalletAccountHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFundingPaymentArray&gt; GetHyperliquidWalletFunding(GetHyperliquidWalletFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Funding one wallet paid or received in `[start, end)`: one row per position per hourly settlement, ordered by timestamp, then symbol. `funding_amount` is the wallet's cash flow in the market's collateral: positive when received, negative when paid. One request covers at most 31 days; page through longer histories one window at a time. Funding payments start September 27, 2025 10:00 UTC; an empty window before that carries `meta.coverage_from` and `meta.notice`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidWalletFunding(new GetHyperliquidWalletFundingRequest
    {
        Address = "0x5b5d51203a0f9079f8aeb098a6523a13f298c060",
        Start = DateTimeOffset.Parse("2026-11-06T00:00:00Z"),
        End = DateTimeOffset.Parse("2026-11-06T02:00:00Z"),
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingPaymentArray
}
catch (ApiException<GetHyperliquidWalletFundingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidWalletFundingRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletFundingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingPaymentArray](src/Xarchive0/Models/ApiResponseFundingPaymentArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidWalletFundingError](src/Xarchive0/Errors/GetHyperliquidWalletFundingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePositionChangeArray&gt; GetHyperliquidWalletPositionChanges(GetHyperliquidWalletPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Position change log of one wallet in `[start, end)`: every trade, liquidation, deleverage, or settlement leg with the position before and after, in timestamp order. `end` is clamped to `meta.built_through`. A window too large to answer in time returns an error asking for a narrower one. The change log starts May 25, 2025 15:00 UTC, so as-of reads reach back to then; hourly history starts June 7, 2026 18:00 UTC; live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidWalletPositionChanges(
        new GetHyperliquidWalletPositionChangesRequest
        {
            Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionChangeArray
}
catch (ApiException<GetHyperliquidWalletPositionChangesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidWalletPositionChangesRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletPositionChangesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionChangeArray](src/Xarchive0/Models/ApiResponsePositionChangeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidWalletPositionChangesError](src/Xarchive0/Errors/GetHyperliquidWalletPositionChangesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWalletPositions&gt; GetHyperliquidWalletPositions(GetHyperliquidWalletPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Open positions of one wallet: the latest live snapshot, or the state at `timestamp`. Hyperliquid core also returns the account summary on the first page of a snapshot read. An empty result reports `account_seen`. The change log starts May 25, 2025 15:00 UTC, so as-of reads reach back to then; hourly history starts June 7, 2026 18:00 UTC; live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidWalletPositions(
        new GetHyperliquidWalletPositionsRequest
        {
            Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseWalletPositions
}
catch (ApiException<GetHyperliquidWalletPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidWalletPositionsRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletPositions](src/Xarchive0/Models/ApiResponseWalletPositions.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidWalletPositionsError](src/Xarchive0/Errors/GetHyperliquidWalletPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePositionArray&gt; GetHyperliquidWalletPositionsHistory(GetHyperliquidWalletPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly position rows of one wallet in `[start, end)`, one row per open position per committed hour, each with `snapshot_ts`. The change log starts May 25, 2025 15:00 UTC, so as-of reads reach back to then; hourly history starts June 7, 2026 18:00 UTC; live snapshots refresh every 5 minutes. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidPositions.GetHyperliquidWalletPositionsHistory(
        new GetHyperliquidWalletPositionsHistoryRequest
        {
            Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionArray
}
catch (ApiException<GetHyperliquidWalletPositionsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidWalletPositionsHistoryRequest](src/Xarchive0/Requests/HyperliquidPositions/GetHyperliquidWalletPositionsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionArray](src/Xarchive0/Models/ApiResponsePositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidWalletPositionsHistoryError](src/Xarchive0/Errors/GetHyperliquidWalletPositionsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidTrades

> Source: [HyperliquidTrades](src/Xarchive0/Api/HyperliquidTrades.cs)

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetHyperliquidTrades(GetHyperliquidTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical trades (fills) for a coin within a time range. Includes full execution details like fees, PnL, and position direction. Data available from April 2023. History before 2025-03-22 comes from a capped per-user API backfill and is incomplete, especially for maker-side and high-volume activity.

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidTrades.GetHyperliquidTrades(new GetHyperliquidTradesRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetHyperliquidTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidTradesRequest](src/Xarchive0/Requests/HyperliquidTrades/GetHyperliquidTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidTradesError](src/Xarchive0/Errors/GetHyperliquidTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidWallets

> Source: [HyperliquidWallets](src/Xarchive0/Api/HyperliquidWallets.cs)

<details>
<summary><code>Task&lt;ApiResponseWalletClassifyData&gt; ClassifyHyperliquidWallets(ClassifyHyperliquidWalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return precomputed daily behavioral metrics for active Hyperliquid wallets with filtering, sorting, and pagination. Explicit endpoint cost is 10 credits per request, with row-based metering applied to returned wallet count where enabled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidWallets.ClassifyHyperliquidWallets(new ClassifyHyperliquidWalletsRequest
    {
        Date = DateTimeOffset.Parse("2026-06-16T00:00:00Z"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWalletClassifyData
}
catch (ApiException<ClassifyHyperliquidWalletsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ClassifyHyperliquidWalletsRequest](src/Xarchive0/Requests/HyperliquidWallets/ClassifyHyperliquidWalletsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletClassifyData](src/Xarchive0/Models/ApiResponseWalletClassifyData.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ClassifyHyperliquidWalletsError](src/Xarchive0/Errors/ClassifyHyperliquidWalletsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWalletProfile&gt; GetHyperliquidWalletProfile(GetHyperliquidWalletProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Behavioral metrics for one wallet on Hyperliquid perpetuals over the last `hours`: order mix (cancel, fill, IOC, post-only, TP/SL, and trigger ratios), order sizes, cancel speed, fill volume and maker share, fees, realized PnL, liquidations, and TWAP, client order ID, priority gas, and builder usage. Without `coin`, metrics come from daily aggregates: every UTC day that overlaps the window counts in full, and `unique_coins_traded` and `unique_fill_coins` are the largest single-day counts. With `coin`, the window is exact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidWallets.GetHyperliquidWalletProfile(new GetHyperliquidWalletProfileRequest
    {
        Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        Coin = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWalletProfile
}
catch (ApiException<GetHyperliquidWalletProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidWalletProfileRequest](src/Xarchive0/Requests/HyperliquidWallets/GetHyperliquidWalletProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletProfile](src/Xarchive0/Models/ApiResponseWalletProfile.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidWalletProfileError](src/Xarchive0/Errors/GetHyperliquidWalletProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidSpot

> Source: [HyperliquidSpot](src/Xarchive0/Api/HyperliquidSpot.cs)

<details>
<summary><code>Task&lt;ApiResponseSpotFreshness&gt; GetHyperliquidSpotFreshness(GetHyperliquidSpotFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check when Spot order book, trade, L4, orders, and TWAP data was last updated for a Hyperliquid Spot pair.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotFreshness(new GetHyperliquidSpotFreshnessRequest
    {
        Symbol = "HYPE-USDC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseSpotFreshness
}
catch (ApiException<GetHyperliquidSpotFreshnessError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotFreshnessRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotFreshnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseSpotFreshness](src/Xarchive0/Models/ApiResponseSpotFreshness.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotFreshnessError](src/Xarchive0/Errors/GetHyperliquidSpotFreshnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidSpotOrderbookL4DiffsResponse&gt; GetHyperliquidSpotL4Diffs(GetHyperliquidSpotL4DiffsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get per-order diff events for Hyperliquid Spot L4 reconstruction. Diff items may include an optional insert_before field (order ID or null): for a new ALO order granted queue priority, it names the resting order this one is inserted ahead of within its price level. null or absent means tail append. Present on data from 2026-07-21 onward.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotL4Diffs(new GetHyperliquidSpotL4DiffsRequest
    {
        Symbol = "HYPE-USDC",
        Start = 1704067200000L,
        End = 1704070800000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidSpotOrderbookL4DiffsResponse
}
catch (ApiException<GetHyperliquidSpotL4DiffsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotL4DiffsRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4DiffsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidSpotOrderbookL4DiffsResponse](src/Xarchive0/Models/V1HyperliquidSpotOrderbookL4DiffsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotL4DiffsError](src/Xarchive0/Errors/GetHyperliquidSpotL4DiffsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBookArray&gt; GetHyperliquidSpotL4History(GetHyperliquidSpotL4HistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical Hyperliquid Spot L4 order book reconstruction windows. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotL4History(new GetHyperliquidSpotL4HistoryRequest
    {
        Symbol = "HYPE-USDC",
        Start = 1704067200000L,
        End = 1704070800000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBookArray
}
catch (ApiException<GetHyperliquidSpotL4HistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotL4HistoryRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4HistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBookArray](src/Xarchive0/Models/ApiResponseL4OrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotL4HistoryError](src/Xarchive0/Errors/GetHyperliquidSpotL4HistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL4OrderBook&gt; GetHyperliquidSpotL4Orderbook(GetHyperliquidSpotL4OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the L4 order-level reconstruction checkpoint for a Hyperliquid Spot pair. Within each price level, bids and asks are ordered by true queue priority (ALO priority insertions included), not by placement time. Depth truncation is by order count, so the orders at a depth cut can differ from responses served before 2026-07-21.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotL4Orderbook(new GetHyperliquidSpotL4OrderbookRequest
    {
        Symbol = "HYPE-USDC",
        Timestamp = 1767225600000L,
        Depth = 20L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL4OrderBook
}
catch (ApiException<GetHyperliquidSpotL4OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotL4OrderbookRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotL4OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL4OrderBook](src/Xarchive0/Models/ApiResponseL4OrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotL4OrderbookError](src/Xarchive0/Errors/GetHyperliquidSpotL4OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1HyperliquidSpotOrdersHistoryResponse&gt; GetHyperliquidSpotOrderHistory(GetHyperliquidSpotOrderHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical order events for a Hyperliquid Spot pair.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotOrderHistory(new GetHyperliquidSpotOrderHistoryRequest
    {
        Symbol = "HYPE-USDC",
        Start = 1767225600000L,
        End = 1767225600000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1HyperliquidSpotOrdersHistoryResponse
}
catch (ApiException<GetHyperliquidSpotOrderHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotOrderHistoryRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotOrderHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1HyperliquidSpotOrdersHistoryResponse](src/Xarchive0/Models/V1HyperliquidSpotOrdersHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotOrderHistoryError](src/Xarchive0/Errors/GetHyperliquidSpotOrderHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBook&gt; GetHyperliquidSpotOrderbook(GetHyperliquidSpotOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest Hyperliquid Spot order book snapshot for a pair, or a historical snapshot when timestamp is supplied.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotOrderbook(new GetHyperliquidSpotOrderbookRequest
    {
        Symbol = "HYPE-USDC",
        Timestamp = 1704067200000L,
        Depth = 20,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBook
}
catch (ApiException<GetHyperliquidSpotOrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotOrderbookRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotOrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBook](src/Xarchive0/Models/ApiResponseOrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotOrderbookError](src/Xarchive0/Errors/GetHyperliquidSpotOrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseSpotPair&gt; GetHyperliquidSpotPair(GetHyperliquidSpotPairRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get metadata for one Hyperliquid Spot pair.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotPair(new GetHyperliquidSpotPairRequest
    {
        Symbol = "HYPE-USDC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseSpotPair
}
catch (ApiException<GetHyperliquidSpotPairError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotPairRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotPairRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseSpotPair](src/Xarchive0/Models/ApiResponseSpotPair.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotPairError](src/Xarchive0/Errors/GetHyperliquidSpotPairError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseSpotPairArray&gt; GetHyperliquidSpotPairs(GetHyperliquidSpotPairsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Hyperliquid Spot pairs available through 0xArchive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotPairs(new GetHyperliquidSpotPairsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseSpotPairArray
}
catch (ApiException<GetHyperliquidSpotPairsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotPairsRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotPairsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseSpotPairArray](src/Xarchive0/Models/ApiResponseSpotPairArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotPairsError](src/Xarchive0/Errors/GetHyperliquidSpotPairsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetHyperliquidSpotTrades(GetHyperliquidSpotTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get bounded historical trades for a Hyperliquid Spot pair.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotTrades(new GetHyperliquidSpotTradesRequest
    {
        Symbol = "HYPE-USDC",
        Start = 1704067200000L,
        End = 1704070800000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetHyperliquidSpotTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotTradesRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotTradesError](src/Xarchive0/Errors/GetHyperliquidSpotTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseSpotTwapArray&gt; GetHyperliquidSpotTwap(GetHyperliquidSpotTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get TWAP data for a Hyperliquid Spot pair.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotTwap(new GetHyperliquidSpotTwapRequest
    {
        Symbol = "HYPE-USDC",
        Start = 1704067200000L,
        End = 1704070800000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseSpotTwapArray
}
catch (ApiException<GetHyperliquidSpotTwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotTwapRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotTwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseSpotTwapArray](src/Xarchive0/Models/ApiResponseSpotTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotTwapError](src/Xarchive0/Errors/GetHyperliquidSpotTwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseSpotTwapArray&gt; GetHyperliquidSpotUserTwap(GetHyperliquidSpotUserTwapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get TWAP data scoped to a Hyperliquid user address.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetHyperliquidSpotUserTwap(new GetHyperliquidSpotUserTwapRequest
    {
        User = "0x0000000000000000000000000000000000000000",
        Start = 1704067200000L,
        End = 1704070800000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseSpotTwapArray
}
catch (ApiException<GetHyperliquidSpotUserTwapError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotUserTwapRequest](src/Xarchive0/Requests/HyperliquidSpot/GetHyperliquidSpotUserTwapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseSpotTwapArray](src/Xarchive0/Models/ApiResponseSpotTwapArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotUserTwapError](src/Xarchive0/Errors/GetHyperliquidSpotUserTwapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetSpotTradesRecent(GetSpotTradesRecentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the most recent trades for a Hyperliquid spot pair, ordered by timestamp descending.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpot.GetSpotTradesRecent(new GetSpotTradesRecentRequest
    {
        Symbol = "HYPE-USDC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetSpotTradesRecentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpotTradesRecentRequest](src/Xarchive0/Requests/HyperliquidSpot/GetSpotTradesRecentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetSpotTradesRecentError](src/Xarchive0/Errors/GetSpotTradesRecentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidSpotCandles

> Source: [HyperliquidSpotCandles](src/Xarchive0/Api/HyperliquidSpotCandles.cs)

<details>
<summary><code>Task&lt;ApiResponseCandleArray&gt; GetSpotCandles(GetSpotCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Historical OHLCV candle data for a Hyperliquid spot pair, aggregated from archived spot trade data. Coverage matches archived spot trade history, beginning 2025-03-22.

**Available Intervals:** 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpotCandles.GetSpotCandles(new GetSpotCandlesRequest
    {
        Symbol = "PURR-USDC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCandleArray
}
catch (ApiException<GetSpotCandlesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpotCandlesRequest](src/Xarchive0/Requests/HyperliquidSpotCandles/GetSpotCandlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCandleArray](src/Xarchive0/Models/ApiResponseCandleArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetSpotCandlesError](src/Xarchive0/Errors/GetSpotCandlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HyperliquidSpotOrderBook

> Source: [HyperliquidSpotOrderBook](src/Xarchive0/Api/HyperliquidSpotOrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseOrderBookArray&gt; GetHyperliquidSpotOrderbookHistory(GetHyperliquidSpotOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical Hyperliquid Spot L2 order book snapshots for a pair. The route is scoped to Spot pair symbols such as `HYPE-USDC`; do not use core perp symbols or HIP identifiers. Explicit endpoint cost is 5 credits per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HyperliquidSpotOrderBook.GetHyperliquidSpotOrderbookHistory(
        new GetHyperliquidSpotOrderbookHistoryRequest
        {
            Symbol = "HYPE-USDC",
            Depth = 20,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseOrderBookArray
}
catch (ApiException<GetHyperliquidSpotOrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHyperliquidSpotOrderbookHistoryRequest](src/Xarchive0/Requests/HyperliquidSpotOrderBook/GetHyperliquidSpotOrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBookArray](src/Xarchive0/Models/ApiResponseOrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetHyperliquidSpotOrderbookHistoryError](src/Xarchive0/Errors/GetHyperliquidSpotOrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Legacy

> Source: [Legacy](src/Xarchive0/Api/Legacy.cs)

<details>
<summary><code>Task&lt;ApiResponseFundingRate&gt; GetCurrentFunding(GetCurrentFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/funding/{symbol}/current`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get the latest funding rate for a coin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetCurrentFunding(new GetCurrentFundingRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRate
}
catch (ApiException<GetCurrentFundingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentFundingRequest](src/Xarchive0/Requests/Legacy/GetCurrentFundingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRate](src/Xarchive0/Models/ApiResponseFundingRate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentFundingError](src/Xarchive0/Errors/GetCurrentFundingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOpenInterest&gt; GetCurrentOpenInterest(GetCurrentOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/openinterest/{symbol}/current`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get the latest open interest value and market context.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetCurrentOpenInterest(new GetCurrentOpenInterestRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOpenInterest
}
catch (ApiException<GetCurrentOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentOpenInterestRequest](src/Xarchive0/Requests/Legacy/GetCurrentOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterest](src/Xarchive0/Models/ApiResponseOpenInterest.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentOpenInterestError](src/Xarchive0/Errors/GetCurrentOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFundingRateArray&gt; GetFundingHistory(GetFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/funding/{symbol}`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get historical funding rates. Hyperliquid settles funding every hour.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetFundingHistory(new GetFundingHistoryRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRateArray
}
catch (ApiException<GetFundingHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFundingHistoryRequest](src/Xarchive0/Requests/Legacy/GetFundingHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRateArray](src/Xarchive0/Models/ApiResponseFundingRateArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetFundingHistoryError](src/Xarchive0/Errors/GetFundingHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseInstrument&gt; GetInstrument(GetInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/instruments/{symbol}`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get details for a specific trading instrument.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetInstrument(new GetInstrumentRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseInstrument
}
catch (ApiException<GetInstrumentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInstrumentRequest](src/Xarchive0/Requests/Legacy/GetInstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseInstrument](src/Xarchive0/Models/ApiResponseInstrument.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetInstrumentError](src/Xarchive0/Errors/GetInstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOpenInterestArray&gt; GetOpenInterest(GetOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/openinterest/{symbol}`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get historical open interest data with associated market context (mark price, oracle price, volume, etc.).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetOpenInterest(new GetOpenInterestRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOpenInterestArray
}
catch (ApiException<GetOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOpenInterestRequest](src/Xarchive0/Requests/Legacy/GetOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterestArray](src/Xarchive0/Models/ApiResponseOpenInterestArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetOpenInterestError](src/Xarchive0/Errors/GetOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBook&gt; GetOrderbook(GetOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/orderbook/{symbol}`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get the latest deprecated compatibility order book snapshot for a coin, or at a specific timestamp. This Hyperliquid compatibility route is capped at the native 20 price levels per side.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetOrderbook(new GetOrderbookRequest
    {
        Symbol = "BTC",
        Timestamp = 1704067200000L,
        Depth = 20,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBook
}
catch (ApiException<GetOrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOrderbookRequest](src/Xarchive0/Requests/Legacy/GetOrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBook](src/Xarchive0/Models/ApiResponseOrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetOrderbookError](src/Xarchive0/Errors/GetOrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBookArray&gt; GetOrderbookHistory(GetOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/orderbook/{symbol}/history`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get historical deprecated compatibility order book snapshots within a time range. Historical windows use `start` and `end` Unix-millisecond query parameters. This Hyperliquid compatibility route is capped at 20 levels per side.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetOrderbookHistory(new GetOrderbookHistoryRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBookArray
}
catch (ApiException<GetOrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOrderbookHistoryRequest](src/Xarchive0/Requests/Legacy/GetOrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBookArray](src/Xarchive0/Models/ApiResponseOrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetOrderbookHistoryError](src/Xarchive0/Errors/GetOrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetTrades(GetTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/trades/{symbol}`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get historical trades (fills) for a coin within a time range. Includes full execution details like fees, PnL, and position direction.

**Pagination:** Use the `cursor` parameter with the timestamp from the previous response's `next_cursor` for efficient pagination through large datasets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetTrades(new GetTradesRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTradesRequest](src/Xarchive0/Requests/Legacy/GetTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetTradesError](src/Xarchive0/Errors/GetTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseTradeArray&gt; GetTradesCursor(GetTradesCursorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/trades/{symbol}`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get historical trades using cursor-based pagination. This is the same as `/v1/trades/{symbol}` with cursor pagination (which is now the default). This endpoint is maintained for backwards compatibility and explicit cursor-only usage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.GetTradesCursor(new GetTradesCursorRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseTradeArray
}
catch (ApiException<GetTradesCursorError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTradesCursorRequest](src/Xarchive0/Requests/Legacy/GetTradesCursorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseTradeArray](src/Xarchive0/Models/ApiResponseTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetTradesCursorError](src/Xarchive0/Errors/GetTradesCursorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseInstrumentArray&gt; ListInstruments(ListInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Deprecated:** use `/v1/hyperliquid/instruments`, which serves the same Hyperliquid data. Responses carry `Deprecation: true` and `Link: ; rel="successor-version"`. No removal date is set.

Get all available trading instruments with their specifications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Legacy.ListInstruments(new ListInstrumentsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseInstrumentArray
}
catch (ApiException<ListInstrumentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstrumentsRequest](src/Xarchive0/Requests/Legacy/ListInstrumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseInstrumentArray](src/Xarchive0/Models/ApiResponseInstrumentArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListInstrumentsError](src/Xarchive0/Errors/ListInstrumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterCandles

> Source: [LighterCandles](src/Xarchive0/Api/LighterCandles.cs)

<details>
<summary><code>Task&lt;ApiResponseCandleArray&gt; GetLighterCandles(GetLighterCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical OHLCV candle data. Supports multiple intervals from 1 minute to 1 week. Data available from August 2025.

**Available Intervals:** 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterCandles.GetLighterCandles(new GetLighterCandlesRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCandleArray
}
catch (ApiException<GetLighterCandlesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterCandlesRequest](src/Xarchive0/Requests/LighterCandles/GetLighterCandlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCandleArray](src/Xarchive0/Models/ApiResponseCandleArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterCandlesError](src/Xarchive0/Errors/GetLighterCandlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterConvenience

> Source: [LighterConvenience](src/Xarchive0/Api/LighterConvenience.cs)

<details>
<summary><code>Task&lt;ApiResponseCoinFreshness&gt; GetLighterFreshness(GetLighterFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check when data was last updated for each data type for a specific Lighter coin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterConvenience.GetLighterFreshness(new GetLighterFreshnessRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinFreshness
}
catch (ApiException<GetLighterFreshnessError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterFreshnessRequest](src/Xarchive0/Requests/LighterConvenience/GetLighterFreshnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinFreshness](src/Xarchive0/Models/ApiResponseCoinFreshness.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterFreshnessError](src/Xarchive0/Errors/GetLighterFreshnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePriceSnapshotArray&gt; GetLighterPriceHistory(GetLighterPriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get mark/oracle price history. Lightweight projection of open interest data returning only price fields.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterConvenience.GetLighterPriceHistory(new GetLighterPriceHistoryRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponsePriceSnapshotArray
}
catch (ApiException<GetLighterPriceHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterPriceHistoryRequest](src/Xarchive0/Requests/LighterConvenience/GetLighterPriceHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePriceSnapshotArray](src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterPriceHistoryError](src/Xarchive0/Errors/GetLighterPriceHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCoinSummary&gt; GetLighterSummary(GetLighterSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a combined market summary including price, funding, and open interest in a single call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterConvenience.GetLighterSummary(new GetLighterSummaryRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinSummary
}
catch (ApiException<GetLighterSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterSummaryRequest](src/Xarchive0/Requests/LighterConvenience/GetLighterSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinSummary](src/Xarchive0/Models/ApiResponseCoinSummary.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterSummaryError](src/Xarchive0/Errors/GetLighterSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterFunding

> Source: [LighterFunding](src/Xarchive0/Api/LighterFunding.cs)

<details>
<summary><code>Task&lt;ApiResponseFundingRate&gt; GetCurrentLighterFunding(GetCurrentLighterFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest Lighter funding rate for a coin. `funding_rate` is a fractional, non-annualized decimal, not percentage points.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterFunding.GetCurrentLighterFunding(new GetCurrentLighterFundingRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRate
}
catch (ApiException<GetCurrentLighterFundingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentLighterFundingRequest](src/Xarchive0/Requests/LighterFunding/GetCurrentLighterFundingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRate](src/Xarchive0/Models/ApiResponseFundingRate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentLighterFundingError](src/Xarchive0/Errors/GetCurrentLighterFundingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFundingRateArray&gt; GetLighterFundingHistory(GetLighterFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical Lighter funding rates. `funding_rate` is a fractional, non-annualized decimal, not percentage points. Data available from August 2025.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterFunding.GetLighterFundingHistory(new GetLighterFundingHistoryRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseFundingRateArray
}
catch (ApiException<GetLighterFundingHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterFundingHistoryRequest](src/Xarchive0/Requests/LighterFunding/GetLighterFundingHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRateArray](src/Xarchive0/Models/ApiResponseFundingRateArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterFundingHistoryError](src/Xarchive0/Errors/GetLighterFundingHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterInstruments

> Source: [LighterInstruments](src/Xarchive0/Api/LighterInstruments.cs)

<details>
<summary><code>Task&lt;ApiResponseLighterInstrument&gt; GetLighterInstrument(GetLighterInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details for a specific Lighter trading instrument. Returns a `LighterInstrument` object which includes fees, market ID, and minimum order amounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterInstruments.GetLighterInstrument(new GetLighterInstrumentRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterInstrument
}
catch (ApiException<GetLighterInstrumentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterInstrumentRequest](src/Xarchive0/Requests/LighterInstruments/GetLighterInstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterInstrument](src/Xarchive0/Models/ApiResponseLighterInstrument.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterInstrumentError](src/Xarchive0/Errors/GetLighterInstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLighterInstrumentArray&gt; ListLighterInstruments(ListLighterInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get all available Lighter trading instruments with their specifications. Returns `LighterInstrument` objects which include fees, market IDs, and minimum order amounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterInstruments.ListLighterInstruments(new ListLighterInstrumentsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterInstrumentArray
}
catch (ApiException<ListLighterInstrumentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLighterInstrumentsRequest](src/Xarchive0/Requests/LighterInstruments/ListLighterInstrumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterInstrumentArray](src/Xarchive0/Models/ApiResponseLighterInstrumentArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListLighterInstrumentsError](src/Xarchive0/Errors/ListLighterInstrumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterL3OrderBook

> Source: [LighterL3OrderBook](src/Xarchive0/Api/LighterL3OrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseL3OrderBook&gt; GetLighterL3Orderbook(GetLighterL3OrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current Lighter L3 order-level snapshot with price, remaining size, order_index, and owner_account_index. Returns up to 250 resting orders per side.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterL3OrderBook.GetLighterL3Orderbook(new GetLighterL3OrderbookRequest
    {
        Symbol = "ETH",
        Timestamp = 1773273600000L,
        Account = 281474976710654L,
        Depth = 50L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL3OrderBook
}
catch (ApiException<GetLighterL3OrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterL3OrderbookRequest](src/Xarchive0/Requests/LighterL3OrderBook/GetLighterL3OrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL3OrderBook](src/Xarchive0/Models/ApiResponseL3OrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterL3OrderbookError](src/Xarchive0/Errors/GetLighterL3OrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseL3OrderBookArray&gt; GetLighterL3OrderbookHistory(GetLighterL3OrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical Lighter L3 order-level snapshots with price, remaining size, order_index, and owner_account_index. The public checkpoint-history response is an array of snapshots; each snapshot returns up to 250 resting orders per side. Snapshots are checkpoints; optional `account` filters by numeric account index. Data available from March 2026.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterL3OrderBook.GetLighterL3OrderbookHistory(new GetLighterL3OrderbookHistoryRequest
    {
        Symbol = "ETH",
        Start = 1773273600000L,
        End = 1773273900000L,
        Account = 281474976710654L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseL3OrderBookArray
}
catch (ApiException<GetLighterL3OrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterL3OrderbookHistoryRequest](src/Xarchive0/Requests/LighterL3OrderBook/GetLighterL3OrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseL3OrderBookArray](src/Xarchive0/Models/ApiResponseL3OrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterL3OrderbookHistoryError](src/Xarchive0/Errors/GetLighterL3OrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterLiquidations

> Source: [LighterLiquidations](src/Xarchive0/Api/LighterLiquidations.cs)

<details>
<summary><code>Task&lt;ApiResponseLighterLiquidationVolumeArray&gt; GetLighterLiquidationVolume(GetLighterLiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get aggregated Lighter liquidation volume in time-bucketed intervals. Long/short classification follows Lighter liquidation trade semantics. Explicit endpoint cost is 3 credits per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterLiquidations.GetLighterLiquidationVolume(new GetLighterLiquidationVolumeRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterLiquidationVolumeArray
}
catch (ApiException<GetLighterLiquidationVolumeError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterLiquidationVolumeRequest](src/Xarchive0/Requests/LighterLiquidations/GetLighterLiquidationVolumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterLiquidationVolumeArray](src/Xarchive0/Models/ApiResponseLighterLiquidationVolumeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterLiquidationVolumeError](src/Xarchive0/Errors/GetLighterLiquidationVolumeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLighterLiquidationArray&gt; GetLighterLiquidations(GetLighterLiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Lighter liquidation events in a bounded time range using cursor pagination. Lighter liquidations are available only from the start of live capture; no public historical backfill is available before that window. Explicit endpoint cost is 3 credits per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterLiquidations.GetLighterLiquidations(new GetLighterLiquidationsRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterLiquidationArray
}
catch (ApiException<GetLighterLiquidationsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterLiquidationsRequest](src/Xarchive0/Requests/LighterLiquidations/GetLighterLiquidationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterLiquidationArray](src/Xarchive0/Models/ApiResponseLighterLiquidationArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterLiquidationsError](src/Xarchive0/Errors/GetLighterLiquidationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOpenInterest

> Source: [LighterOpenInterest](src/Xarchive0/Api/LighterOpenInterest.cs)

<details>
<summary><code>Task&lt;ApiResponseOpenInterest&gt; GetCurrentLighterOpenInterest(GetCurrentLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest open interest value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOpenInterest.GetCurrentLighterOpenInterest(
        new GetCurrentLighterOpenInterestRequest { Symbol = "ETH", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseOpenInterest
}
catch (ApiException<GetCurrentLighterOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentLighterOpenInterestRequest](src/Xarchive0/Requests/LighterOpenInterest/GetCurrentLighterOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterest](src/Xarchive0/Models/ApiResponseOpenInterest.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentLighterOpenInterestError](src/Xarchive0/Errors/GetCurrentLighterOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOpenInterestArray&gt; GetLighterOpenInterest(GetLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical open interest data. Data available from August 2025.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOpenInterest.GetLighterOpenInterest(new GetLighterOpenInterestRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOpenInterestArray
}
catch (ApiException<GetLighterOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterOpenInterestRequest](src/Xarchive0/Requests/LighterOpenInterest/GetLighterOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterestArray](src/Xarchive0/Models/ApiResponseOpenInterestArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterOpenInterestError](src/Xarchive0/Errors/GetLighterOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOrderBook

> Source: [LighterOrderBook](src/Xarchive0/Api/LighterOrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseOrderBook&gt; GetLighterOrderbook(GetLighterOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest order book snapshot for a coin, or at a specific timestamp. Returns L2 depth with price, size, and order count at each level. Tick-level resolution. The book's `timestamp` is the time of its last recorded change at or before the requested instant, or of the checkpoint when nothing changed after it (for the latest book, the newest of these), not the instant requested.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOrderBook.GetLighterOrderbook(new GetLighterOrderbookRequest
    {
        Symbol = "ETH",
        Timestamp = 1704067200000L,
        Depth = 20,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBook
}
catch (ApiException<GetLighterOrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterOrderbookRequest](src/Xarchive0/Requests/LighterOrderBook/GetLighterOrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBook](src/Xarchive0/Models/ApiResponseOrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterOrderbookError](src/Xarchive0/Errors/GetLighterOrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBookArray&gt; GetLighterOrderbookHistory(GetLighterOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical order book snapshots within a time range with configurable resolution. Checkpoint history starts January 29, 2026; 30s/10s/1s start January 30, 2026. Use 'granularity' parameter to control data resolution. At `30s`, `10s` and `1s` granularity, a window that ends after the book's newest recorded change or checkpoint stops there instead of repeating the last book up to `end`.

**Tick-Level Data:**
When `granularity=tick`, the response format changes. Instead of returning snapshots in the `data` array, it returns:
- `checkpoint`: Full orderbook state at the start of the time range
- `deltas`: Array of incremental changes to apply to the checkpoint

This is the most efficient format for reconstructing high-frequency orderbook states. Use the SDK's `OrderBookReconstructor` class for client-side reconstruction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOrderBook.GetLighterOrderbookHistory(new GetLighterOrderbookHistoryRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBookArray
}
catch (ApiException<GetLighterOrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterOrderbookHistoryRequest](src/Xarchive0/Requests/LighterOrderBook/GetLighterOrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBookArray](src/Xarchive0/Models/ApiResponseOrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterOrderbookHistoryError](src/Xarchive0/Errors/GetLighterOrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterPositions

> Source: [LighterPositions](src/Xarchive0/Api/LighterPositions.cs)

<details>
<summary><code>Task&lt;ApiResponsePositionChangeArray&gt; GetLighterAccountPositionChanges(GetLighterAccountPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Position change log of one account in `[start, end)`: every trade, liquidation, deleverage, or settlement leg with the position before and after, in timestamp order. `end` is clamped to `meta.built_through`. A window too large to answer in time returns an error asking for a narrower one. The change log and hourly history start January 17, 2025; live snapshots refresh every 2 minutes. Rows past the trade finalization watermark are preliminary (`finalized: false`). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterAccountPositionChanges(
        new GetLighterAccountPositionChangesRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionChangeArray
}
catch (ApiException<GetLighterAccountPositionChangesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterAccountPositionChangesRequest](src/Xarchive0/Requests/LighterPositions/GetLighterAccountPositionChangesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionChangeArray](src/Xarchive0/Models/ApiResponsePositionChangeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterAccountPositionChangesError](src/Xarchive0/Errors/GetLighterAccountPositionChangesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWalletPositions&gt; GetLighterAccountPositions(GetLighterAccountPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Open positions of one account: the latest live snapshot, or the state at `timestamp`. The first page of a snapshot read without `symbol` also returns the account's position aggregates. An empty result reports `account_seen`. The change log and hourly history start January 17, 2025; live snapshots refresh every 2 minutes. Rows past the trade finalization watermark are preliminary (`finalized: false`). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterAccountPositions(new GetLighterAccountPositionsRequest
    {
        AccountIndex = "513030",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWalletPositions
}
catch (ApiException<GetLighterAccountPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterAccountPositionsRequest](src/Xarchive0/Requests/LighterPositions/GetLighterAccountPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletPositions](src/Xarchive0/Models/ApiResponseWalletPositions.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterAccountPositionsError](src/Xarchive0/Errors/GetLighterAccountPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePositionArray&gt; GetLighterAccountPositionsHistory(GetLighterAccountPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly position rows of one account in `[start, end)`, one row per open position per committed hour, each with `snapshot_ts`. The change log and hourly history start January 17, 2025; live snapshots refresh every 2 minutes. Rows past the trade finalization watermark are preliminary (`finalized: false`). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterAccountPositionsHistory(
        new GetLighterAccountPositionsHistoryRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionArray
}
catch (ApiException<GetLighterAccountPositionsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterAccountPositionsHistoryRequest](src/Xarchive0/Requests/LighterPositions/GetLighterAccountPositionsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionArray](src/Xarchive0/Models/ApiResponsePositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterAccountPositionsHistoryError](src/Xarchive0/Errors/GetLighterAccountPositionsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetLighterAccountSummary(GetLighterAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Position aggregates of one account at the latest live snapshot: totals, long and short value, and the number of open positions. Lighter returns position aggregates only, not balances. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterAccountSummary(new GetLighterAccountSummaryRequest
    {
        AccountIndex = "513030",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetLighterAccountSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterAccountSummaryRequest](src/Xarchive0/Requests/LighterPositions/GetLighterAccountSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterAccountSummaryError](src/Xarchive0/Errors/GetLighterAccountSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetLighterAccountSummaryHistory(GetLighterAccountSummaryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly position aggregates of one account in `[start, end)`, one point per committed hour (hours with no open position read as zeros). Takes no `symbol` or `dex` filter. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterAccountSummaryHistory(
        new GetLighterAccountSummaryHistoryRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetLighterAccountSummaryHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterAccountSummaryHistoryRequest](src/Xarchive0/Requests/LighterPositions/GetLighterAccountSummaryHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterAccountSummaryHistoryError](src/Xarchive0/Errors/GetLighterAccountSummaryHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLighterL1Accounts&gt; GetLighterAccountsByL1(GetLighterAccountsByL1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the Lighter mainnet account indices owned by an L1 address, with `total_accounts`. Lighter position routes take account indices. Not available on Lighter on Robinhood Chain. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterAccountsByL1(new GetLighterAccountsByL1Request
    {
        L1Address = "0x31ca8395cf837de08b24da3f660e77761dfb974b",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterL1Accounts
}
catch (ApiException<GetLighterAccountsByL1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterAccountsByL1Request](src/Xarchive0/Requests/LighterPositions/GetLighterAccountsByL1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterL1Accounts](src/Xarchive0/Models/ApiResponseLighterL1Accounts.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterAccountsByL1Error](src/Xarchive0/Errors/GetLighterAccountsByL1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetLighterAllPositions(GetLighterAllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position across all markets at one committed hourly snapshot (default: the latest), for bulk loading. Each row carries `snapshot_ts`. System accounts are excluded unless `include_system=true`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterAllPositions(new GetLighterAllPositionsRequest
    {
        Hour = 1789999200000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetLighterAllPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterAllPositionsRequest](src/Xarchive0/Requests/LighterPositions/GetLighterAllPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterAllPositionsError](src/Xarchive0/Errors/GetLighterAllPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetLighterMarketPositions(GetLighterMarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position in one market at the latest live snapshot, or at the committed hourly snapshot `hour`, sorted by position value, largest first. The first page carries `meta.totals` over the whole filtered set. System accounts are excluded unless `include_system=true`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterMarketPositions(new GetLighterMarketPositionsRequest
    {
        Symbol = "BTC",
        Hour = 1789999200000L,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetLighterMarketPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterMarketPositionsRequest](src/Xarchive0/Requests/LighterPositions/GetLighterMarketPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterMarketPositionsError](src/Xarchive0/Errors/GetLighterMarketPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionsSummaryArray&gt; GetLighterMarketPositionsSummary(GetLighterMarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Long and short counts, sizes, values, average entries, and top-10 concentration for one market. Without `start` and `end`, one point at the latest live snapshot; with them, one point per committed hour in `[start, end)`, at most 168 hours per page. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterPositions.GetLighterMarketPositionsSummary(
        new GetLighterMarketPositionsSummaryRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseMarketPositionsSummaryArray
}
catch (ApiException<GetLighterMarketPositionsSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterMarketPositionsSummaryRequest](src/Xarchive0/Requests/LighterPositions/GetLighterMarketPositionsSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionsSummaryArray](src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterMarketPositionsSummaryError](src/Xarchive0/Errors/GetLighterMarketPositionsSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterTrades

> Source: [LighterTrades](src/Xarchive0/Api/LighterTrades.cs)

<details>
<summary><code>Task&lt;ApiResponseLighterTradeArray&gt; GetLighterRecentTrades(GetLighterRecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the most recent trades for a coin, ordered by timestamp descending.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterTrades.GetLighterRecentTrades(new GetLighterRecentTradesRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterTradeArray
}
catch (ApiException<GetLighterRecentTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterRecentTradesRequest](src/Xarchive0/Requests/LighterTrades/GetLighterRecentTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterTradeArray](src/Xarchive0/Models/ApiResponseLighterTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterRecentTradesError](src/Xarchive0/Errors/GetLighterRecentTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLighterTradeArray&gt; GetLighterTrades(GetLighterTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical trades (fills) for a coin within a time range. Served fill history begins January 17, 2025; exact starts vary by market.

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterTrades.GetLighterTrades(new GetLighterTradesRequest
    {
        Symbol = "ETH",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterTradeArray
}
catch (ApiException<GetLighterTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLighterTradesRequest](src/Xarchive0/Requests/LighterTrades/GetLighterTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterTradeArray](src/Xarchive0/Models/ApiResponseLighterTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetLighterTradesError](src/Xarchive0/Errors/GetLighterTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainCandles

> Source: [LighterOnRobinhoodChainCandles](src/Xarchive0/Api/LighterOnRobinhoodChainCandles.cs)

<details>
<summary><code>Task&lt;ApiResponseCandleArray&gt; GetRhLighterCandles(GetRhLighterCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Lighter on Robinhood Chain OHLCV candles derived from canonical trades, from June 26, 2026. Supports intervals from 1 minute to 1 week. Until candles are enabled for this deployment the route answers with an error instead of empty data.

**Available Intervals:** 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainCandles.GetRhLighterCandles(new GetRhLighterCandlesRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCandleArray
}
catch (ApiException<GetRhLighterCandlesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterCandlesRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainCandles/GetRhLighterCandlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCandleArray](src/Xarchive0/Models/ApiResponseCandleArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterCandlesError](src/Xarchive0/Errors/GetRhLighterCandlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainConvenience

> Source: [LighterOnRobinhoodChainConvenience](src/Xarchive0/Api/LighterOnRobinhoodChainConvenience.cs)

<details>
<summary><code>Task&lt;ApiResponseCoinFreshness&gt; GetRhLighterFreshness(GetRhLighterFreshnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check when data was last updated for each data type for one Lighter on Robinhood Chain market.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainConvenience.GetRhLighterFreshness(
        new GetRhLighterFreshnessRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseCoinFreshness
}
catch (ApiException<GetRhLighterFreshnessError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterFreshnessRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainConvenience/GetRhLighterFreshnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinFreshness](src/Xarchive0/Models/ApiResponseCoinFreshness.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterFreshnessError](src/Xarchive0/Errors/GetRhLighterFreshnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePriceSnapshotArray&gt; GetRhLighterPriceHistory(GetRhLighterPriceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Lighter on Robinhood Chain mark and oracle price history. Lightweight projection of open interest data returning only price fields, from August 22, 2026 18:43 UTC.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainConvenience.GetRhLighterPriceHistory(
        new GetRhLighterPriceHistoryRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponsePriceSnapshotArray
}
catch (ApiException<GetRhLighterPriceHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterPriceHistoryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainConvenience/GetRhLighterPriceHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePriceSnapshotArray](src/Xarchive0/Models/ApiResponsePriceSnapshotArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterPriceHistoryError](src/Xarchive0/Errors/GetRhLighterPriceHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCoinSummary&gt; GetRhLighterSummary(GetRhLighterSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a combined Lighter on Robinhood Chain market summary including price, funding, and open interest in a single call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainConvenience.GetRhLighterSummary(new GetRhLighterSummaryRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCoinSummary
}
catch (ApiException<GetRhLighterSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterSummaryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainConvenience/GetRhLighterSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCoinSummary](src/Xarchive0/Models/ApiResponseCoinSummary.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterSummaryError](src/Xarchive0/Errors/GetRhLighterSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainFunding

> Source: [LighterOnRobinhoodChainFunding](src/Xarchive0/Api/LighterOnRobinhoodChainFunding.cs)

<details>
<summary><code>Task&lt;ApiResponseFundingRate&gt; GetCurrentRhLighterFunding(GetCurrentRhLighterFundingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest Lighter on Robinhood Chain funding rate for a perpetual market. `funding_rate` is a fractional, non-annualized decimal, not percentage points.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainFunding.GetCurrentRhLighterFunding(
        new GetCurrentRhLighterFundingRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseFundingRate
}
catch (ApiException<GetCurrentRhLighterFundingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentRhLighterFundingRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainFunding/GetCurrentRhLighterFundingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRate](src/Xarchive0/Models/ApiResponseFundingRate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentRhLighterFundingError](src/Xarchive0/Errors/GetCurrentRhLighterFundingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseFundingRateArray&gt; GetRhLighterFundingHistory(GetRhLighterFundingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical Lighter on Robinhood Chain funding rates for a perpetual market. `funding_rate` is a fractional, non-annualized decimal, not percentage points. Data available from August 22, 2026 18:43 UTC.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainFunding.GetRhLighterFundingHistory(
        new GetRhLighterFundingHistoryRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseFundingRateArray
}
catch (ApiException<GetRhLighterFundingHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterFundingHistoryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainFunding/GetRhLighterFundingHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseFundingRateArray](src/Xarchive0/Models/ApiResponseFundingRateArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterFundingHistoryError](src/Xarchive0/Errors/GetRhLighterFundingHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainInstruments

> Source: [LighterOnRobinhoodChainInstruments](src/Xarchive0/Api/LighterOnRobinhoodChainInstruments.cs)

<details>
<summary><code>Task&lt;ApiResponseLighterInstrument&gt; GetRhLighterInstrument(GetRhLighterInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the specification of one Lighter on Robinhood Chain market. Returns a `LighterInstrument` object with fees, market ID, and minimum order amounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainInstruments.GetRhLighterInstrument(
        new GetRhLighterInstrumentRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseLighterInstrument
}
catch (ApiException<GetRhLighterInstrumentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterInstrumentRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainInstruments/GetRhLighterInstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterInstrument](src/Xarchive0/Models/ApiResponseLighterInstrument.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterInstrumentError](src/Xarchive0/Errors/GetRhLighterInstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLighterInstrumentArray&gt; ListRhLighterInstruments(ListRhLighterInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List every Lighter on Robinhood Chain market with its specification: 84 USDG-quoted markets, 57 perpetuals (`market_type: perp`, uppercase symbols such as BTC) and 27 spot pairs (`market_type: spot`, dashed symbols such as AAPL-USDG). Returns `LighterInstrument` objects with fees, market IDs, and minimum order amounts. Symbols can match Lighter mainnet symbols but name different markets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainInstruments.ListRhLighterInstruments(
        new ListRhLighterInstrumentsRequest { XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseLighterInstrumentArray
}
catch (ApiException<ListRhLighterInstrumentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRhLighterInstrumentsRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainInstruments/ListRhLighterInstrumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterInstrumentArray](src/Xarchive0/Models/ApiResponseLighterInstrumentArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListRhLighterInstrumentsError](src/Xarchive0/Errors/ListRhLighterInstrumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainLiquidations

> Source: [LighterOnRobinhoodChainLiquidations](src/Xarchive0/Api/LighterOnRobinhoodChainLiquidations.cs)

<details>
<summary><code>Task&lt;ApiResponseLighterLiquidationVolumeArray&gt; GetRhLighterLiquidationVolume(GetRhLighterLiquidationVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get aggregated Lighter on Robinhood Chain liquidation volume in time-bucketed intervals, from June 26, 2026 20:10:26 UTC. Volume before live capture began on August 22, 2026 comes from rows backfilled from the venue's finalized export. Long/short classification follows Lighter liquidation trade semantics. Explicit endpoint cost is 3 credits per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainLiquidations.GetRhLighterLiquidationVolume(
        new GetRhLighterLiquidationVolumeRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseLighterLiquidationVolumeArray
}
catch (ApiException<GetRhLighterLiquidationVolumeError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterLiquidationVolumeRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainLiquidations/GetRhLighterLiquidationVolumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterLiquidationVolumeArray](src/Xarchive0/Models/ApiResponseLighterLiquidationVolumeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterLiquidationVolumeError](src/Xarchive0/Errors/GetRhLighterLiquidationVolumeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLighterLiquidationArray&gt; GetRhLighterLiquidations(GetRhLighterLiquidationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Lighter on Robinhood Chain liquidation events in a bounded time range using cursor pagination. Served from June 26, 2026 20:10:26 UTC. Rows from before live capture began on August 22, 2026 carry `source: "bucket"` and an empty `raw_json`, and live-captured rows carry `source: "ws"` and the venue's raw JSON. The earlier rows were backfilled from the venue's finalized export. Explicit endpoint cost is 3 credits per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainLiquidations.GetRhLighterLiquidations(
        new GetRhLighterLiquidationsRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseLighterLiquidationArray
}
catch (ApiException<GetRhLighterLiquidationsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterLiquidationsRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainLiquidations/GetRhLighterLiquidationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterLiquidationArray](src/Xarchive0/Models/ApiResponseLighterLiquidationArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterLiquidationsError](src/Xarchive0/Errors/GetRhLighterLiquidationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainOpenInterest

> Source: [LighterOnRobinhoodChainOpenInterest](src/Xarchive0/Api/LighterOnRobinhoodChainOpenInterest.cs)

<details>
<summary><code>Task&lt;ApiResponseOpenInterest&gt; GetCurrentRhLighterOpenInterest(GetCurrentRhLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest Lighter on Robinhood Chain open interest value for a perpetual market.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainOpenInterest.GetCurrentRhLighterOpenInterest(
        new GetCurrentRhLighterOpenInterestRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseOpenInterest
}
catch (ApiException<GetCurrentRhLighterOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCurrentRhLighterOpenInterestRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainOpenInterest/GetCurrentRhLighterOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterest](src/Xarchive0/Models/ApiResponseOpenInterest.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetCurrentRhLighterOpenInterestError](src/Xarchive0/Errors/GetCurrentRhLighterOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOpenInterestArray&gt; GetRhLighterOpenInterest(GetRhLighterOpenInterestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical Lighter on Robinhood Chain open interest for a perpetual market. Data available from August 22, 2026 18:43 UTC.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainOpenInterest.GetRhLighterOpenInterest(
        new GetRhLighterOpenInterestRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseOpenInterestArray
}
catch (ApiException<GetRhLighterOpenInterestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterOpenInterestRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainOpenInterest/GetRhLighterOpenInterestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOpenInterestArray](src/Xarchive0/Models/ApiResponseOpenInterestArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterOpenInterestError](src/Xarchive0/Errors/GetRhLighterOpenInterestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainOrderBook

> Source: [LighterOnRobinhoodChainOrderBook](src/Xarchive0/Api/LighterOnRobinhoodChainOrderBook.cs)

<details>
<summary><code>Task&lt;ApiResponseOrderBook&gt; GetRhLighterOrderbook(GetRhLighterOrderbookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the latest Lighter on Robinhood Chain L2 order book, or the book at a specific timestamp. Returns price, size, and order count at each level. Served from August 22, 2026 18:43 UTC. The book's `timestamp` is the time of its last recorded change at or before the requested instant, or of the checkpoint when nothing changed after it (for the latest book, the newest of these), not the instant requested.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainOrderBook.GetRhLighterOrderbook(new GetRhLighterOrderbookRequest
    {
        Symbol = "BTC",
        Timestamp = 1788000000000L,
        Depth = 20,
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseOrderBook
}
catch (ApiException<GetRhLighterOrderbookError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterOrderbookRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainOrderBook/GetRhLighterOrderbookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBook](src/Xarchive0/Models/ApiResponseOrderBook.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterOrderbookError](src/Xarchive0/Errors/GetRhLighterOrderbookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseOrderBookArray&gt; GetRhLighterOrderbookHistory(GetRhLighterOrderbookHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get historical Lighter on Robinhood Chain L2 order book snapshots within a time range with configurable resolution. History starts August 22, 2026 18:43 UTC at every granularity. Use the `granularity` parameter to control data resolution. At `30s`, `10s` and `1s` granularity, a window that ends after the book's newest recorded change or checkpoint stops there instead of repeating the last book up to `end`.

**Tick-Level Data:**
When `granularity=tick`, the response format changes. Instead of returning snapshots in the `data` array, it returns:
- `checkpoint`: Full orderbook state at the start of the time range
- `deltas`: Array of incremental changes to apply to the checkpoint

This is the most efficient format for reconstructing high-frequency orderbook states. Use the SDK's `OrderBookReconstructor` class for client-side reconstruction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainOrderBook.GetRhLighterOrderbookHistory(
        new GetRhLighterOrderbookHistoryRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseOrderBookArray
}
catch (ApiException<GetRhLighterOrderbookHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterOrderbookHistoryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainOrderBook/GetRhLighterOrderbookHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseOrderBookArray](src/Xarchive0/Models/ApiResponseOrderBookArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterOrderbookHistoryError](src/Xarchive0/Errors/GetRhLighterOrderbookHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainPositions

> Source: [LighterOnRobinhoodChainPositions](src/Xarchive0/Api/LighterOnRobinhoodChainPositions.cs)

<details>
<summary><code>Task&lt;ApiResponsePositionChangeArray&gt; GetRhLighterAccountPositionChanges(GetRhLighterAccountPositionChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Position change log of one account in `[start, end)`: every trade, liquidation, deleverage, or settlement leg with the position before and after, in timestamp order. `end` is clamped to `meta.built_through`. A window too large to answer in time returns an error asking for a narrower one. The change log and hourly history start June 26, 2026; live snapshots refresh every 2 minutes. Values are in USDG. Rows past the trade finalization watermark are preliminary (`finalized: false`). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterAccountPositionChanges(
        new GetRhLighterAccountPositionChangesRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionChangeArray
}
catch (ApiException<GetRhLighterAccountPositionChangesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterAccountPositionChangesRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountPositionChangesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionChangeArray](src/Xarchive0/Models/ApiResponsePositionChangeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterAccountPositionChangesError](src/Xarchive0/Errors/GetRhLighterAccountPositionChangesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWalletPositions&gt; GetRhLighterAccountPositions(GetRhLighterAccountPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Open positions of one account: the latest live snapshot, or the state at `timestamp`. The first page of a snapshot read without `symbol` also returns the account's position aggregates. An empty result reports `account_seen`. The change log and hourly history start June 26, 2026; live snapshots refresh every 2 minutes. Values are in USDG. Rows past the trade finalization watermark are preliminary (`finalized: false`). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterAccountPositions(
        new GetRhLighterAccountPositionsRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseWalletPositions
}
catch (ApiException<GetRhLighterAccountPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterAccountPositionsRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWalletPositions](src/Xarchive0/Models/ApiResponseWalletPositions.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterAccountPositionsError](src/Xarchive0/Errors/GetRhLighterAccountPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponsePositionArray&gt; GetRhLighterAccountPositionsHistory(GetRhLighterAccountPositionsHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly position rows of one account in `[start, end)`, one row per open position per committed hour, each with `snapshot_ts`. The change log and hourly history start June 26, 2026; live snapshots refresh every 2 minutes. Values are in USDG. Rows past the trade finalization watermark are preliminary (`finalized: false`). Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterAccountPositionsHistory(
        new GetRhLighterAccountPositionsHistoryRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponsePositionArray
}
catch (ApiException<GetRhLighterAccountPositionsHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterAccountPositionsHistoryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountPositionsHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponsePositionArray](src/Xarchive0/Models/ApiResponsePositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterAccountPositionsHistoryError](src/Xarchive0/Errors/GetRhLighterAccountPositionsHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetRhLighterAccountSummary(GetRhLighterAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Position aggregates of one account at the latest live snapshot: totals, long and short value, and the number of open positions. Lighter returns position aggregates only, not balances. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterAccountSummary(
        new GetRhLighterAccountSummaryRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetRhLighterAccountSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterAccountSummaryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterAccountSummaryError](src/Xarchive0/Errors/GetRhLighterAccountSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseAccountSummaryArray&gt; GetRhLighterAccountSummaryHistory(GetRhLighterAccountSummaryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Hourly position aggregates of one account in `[start, end)`, one point per committed hour (hours with no open position read as zeros). Takes no `symbol` or `dex` filter. Billed at 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterAccountSummaryHistory(
        new GetRhLighterAccountSummaryHistoryRequest
        {
            AccountIndex = "513030",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseAccountSummaryArray
}
catch (ApiException<GetRhLighterAccountSummaryHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterAccountSummaryHistoryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAccountSummaryHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseAccountSummaryArray](src/Xarchive0/Models/ApiResponseAccountSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterAccountSummaryHistoryError](src/Xarchive0/Errors/GetRhLighterAccountSummaryHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetRhLighterAllPositions(GetRhLighterAllPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position across all markets at one committed hourly snapshot (default: the latest), for bulk loading. Each row carries `snapshot_ts`. System accounts are excluded unless `include_system=true`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterAllPositions(
        new GetRhLighterAllPositionsRequest { Hour = 1789999200000L, XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetRhLighterAllPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterAllPositionsRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterAllPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterAllPositionsError](src/Xarchive0/Errors/GetRhLighterAllPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionArray&gt; GetRhLighterMarketPositions(GetRhLighterMarketPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every open position in one market at the latest live snapshot, or at the committed hourly snapshot `hour`, sorted by position value, largest first. The first page carries `meta.totals` over the whole filtered set. System accounts are excluded unless `include_system=true`. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterMarketPositions(
        new GetRhLighterMarketPositionsRequest
        {
            Symbol = "BTC",
            Hour = 1789999200000L,
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseMarketPositionArray
}
catch (ApiException<GetRhLighterMarketPositionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterMarketPositionsRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterMarketPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionArray](src/Xarchive0/Models/ApiResponseMarketPositionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterMarketPositionsError](src/Xarchive0/Errors/GetRhLighterMarketPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseMarketPositionsSummaryArray&gt; GetRhLighterMarketPositionsSummary(GetRhLighterMarketPositionsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Long and short counts, sizes, values, average entries, and top-10 concentration for one market. Without `start` and `end`, one point at the latest live snapshot; with them, one point per committed hour in `[start, end)`, at most 168 hours per page. Billed at 1 credit per 1,000 rows returned, minimum 1 credit per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainPositions.GetRhLighterMarketPositionsSummary(
        new GetRhLighterMarketPositionsSummaryRequest
        {
            Symbol = "BTC",
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseMarketPositionsSummaryArray
}
catch (ApiException<GetRhLighterMarketPositionsSummaryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterMarketPositionsSummaryRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainPositions/GetRhLighterMarketPositionsSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseMarketPositionsSummaryArray](src/Xarchive0/Models/ApiResponseMarketPositionsSummaryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterMarketPositionsSummaryError](src/Xarchive0/Errors/GetRhLighterMarketPositionsSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LighterOnRobinhoodChainTrades

> Source: [LighterOnRobinhoodChainTrades](src/Xarchive0/Api/LighterOnRobinhoodChainTrades.cs)

<details>
<summary><code>Task&lt;ApiResponseLighterTradeArray&gt; GetRhLighterRecentTrades(GetRhLighterRecentTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the most recent Lighter on Robinhood Chain trades, ordered by timestamp descending. Includes preliminary real-time rows (`source: "ws"`) past `meta.finalized_through`; `meta.preliminary_row_count` reports how many rows in the page are not final yet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainTrades.GetRhLighterRecentTrades(
        new GetRhLighterRecentTradesRequest { Symbol = "BTC", XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseLighterTradeArray
}
catch (ApiException<GetRhLighterRecentTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterRecentTradesRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainTrades/GetRhLighterRecentTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterTradeArray](src/Xarchive0/Models/ApiResponseLighterTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterRecentTradesError](src/Xarchive0/Errors/GetRhLighterRecentTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseLighterTradeArray&gt; GetRhLighterTrades(GetRhLighterTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get canonical Lighter on Robinhood Chain trades (two fill rows per trade, one per account) within a time range. Served from the venue launch on June 26, 2026 20:10:26 UTC. History is canonical only: `end` is clamped to `meta.finalized_through`, about a day behind real time, and `meta.requested_end` plus `meta.clamped_to` report a clamp. Use `/recent` for the preliminary tier.

**Pagination:** Use the `cursor` parameter with the value from the previous response's `next_cursor` for efficient pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LighterOnRobinhoodChainTrades.GetRhLighterTrades(new GetRhLighterTradesRequest
    {
        Symbol = "BTC",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseLighterTradeArray
}
catch (ApiException<GetRhLighterTradesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRhLighterTradesRequest](src/Xarchive0/Requests/LighterOnRobinhoodChainTrades/GetRhLighterTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseLighterTradeArray](src/Xarchive0/Models/ApiResponseLighterTradeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetRhLighterTradesError](src/Xarchive0/Errors/GetRhLighterTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SystemApi

> Source: [SystemApi](src/Xarchive0/Api/SystemApi.cs)

<details>
<summary><code>Task&lt;V1StatusCoverageResponse&gt; GetPublicCoverageStatus(GetPublicCoverageStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the public coverage summary used by status and discovery surfaces. Response is cached by the API for five minutes. This no-auth public utility route reuses the data-quality coverage shape and is not a legacy alias. Without `0xArchive-Version` the body is the route's own object plus `success` and `meta.request_id`; with `0xArchive-Version: 2026-10-01` it is the standard envelope with that object under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.GetPublicCoverageStatus(new GetPublicCoverageStatusRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1StatusCoverageResponse
}
catch (ApiException<GetPublicCoverageStatusError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPublicCoverageStatusRequest](src/Xarchive0/Requests/SystemApi/GetPublicCoverageStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1StatusCoverageResponse](src/Xarchive0/Models/AnyOf/V1StatusCoverageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetPublicCoverageStatusError](src/Xarchive0/Errors/GetPublicCoverageStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1StatusIncidentsResponseGetPublicIncident&gt; GetPublicIncident(GetPublicIncidentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get one data incident by ID for status pages and monitors. No API key is needed and no credits are used. Responses may be cached for up to 60 seconds. The body is always the standard envelope, with the same object as `/v1/data-quality/incidents/{id}` under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.GetPublicIncident(new GetPublicIncidentRequest
    {
        Id = "some example string",
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1StatusIncidentsResponseGetPublicIncident
}
catch (ApiException<GetPublicIncidentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPublicIncidentRequest](src/Xarchive0/Requests/SystemApi/GetPublicIncidentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1StatusIncidentsResponseGetPublicIncident](src/Xarchive0/Models/V1StatusIncidentsResponseGetPublicIncident.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetPublicIncidentError](src/Xarchive0/Errors/GetPublicIncidentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StatsResponse&gt; GetPublicStats(GetPublicStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get lightweight public statistics used by website/product surfaces. This is a no-auth public utility route, not a legacy alias.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.GetPublicStats(new GetPublicStatsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type StatsResponse
}
catch (ApiException<GetPublicStatsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPublicStatsRequest](src/Xarchive0/Requests/SystemApi/GetPublicStatsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StatsResponse](src/Xarchive0/Models/StatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetPublicStatsError](src/Xarchive0/Errors/GetPublicStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;HealthResponse&gt; HealthCheck(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check API health status. No authentication required.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.HealthCheck();
    // TODO: Handle 'response' of type HealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HealthResponse](src/Xarchive0/Models/HealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Xarchive0/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseCapabilityArray&gt; ListCapabilities(ListCapabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

What each venue serves: one row per venue and datatype, with its REST routes, WebSocket channels, whether it streams live and replays history, the first served instant, cadence, page limit and accepted intervals. It is the source for coverage tables and channel lists; `/v1/symbols` gives per-symbol coverage. Public: no API key and no credits. Cached for five minutes. L4 and full-depth WebSocket replay is bulk (speed is ignored) and single-channel only; the `notes` of those rows say so.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.ListCapabilities(new ListCapabilitiesRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseCapabilityArray
}
catch (ApiException<ListCapabilitiesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCapabilitiesRequest](src/Xarchive0/Requests/SystemApi/ListCapabilitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseCapabilityArray](src/Xarchive0/Models/ApiResponseCapabilityArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListCapabilitiesError](src/Xarchive0/Errors/ListCapabilitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1StatusIncidentsResponse&gt; ListPublicIncidents(ListPublicIncidentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List recent data incidents for status pages and monitors, newest first. No API key is needed and no credits are used. Responses may be cached for up to 60 seconds. The body is always the standard envelope, with the same object as `/v1/data-quality/incidents` under `data`. Read-only: use `/v1/data-quality/incidents` for filtering by exchange or time and for paging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.ListPublicIncidents(new ListPublicIncidentsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1StatusIncidentsResponse
}
catch (ApiException<ListPublicIncidentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPublicIncidentsRequest](src/Xarchive0/Requests/SystemApi/ListPublicIncidentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1StatusIncidentsResponse](src/Xarchive0/Models/V1StatusIncidentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListPublicIncidentsError](src/Xarchive0/Errors/ListPublicIncidentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1SymbolsResponse&gt; ListSymbols(ListSymbolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the public market symbol universe across supported 0xArchive venue families. This no-auth feed powers website discovery and can be used before choosing a venue-specific route. It is a public utility route, not a legacy alias. The unfiltered list is large because every HIP-4 outcome side is an entry; pass `exchange` to list only the venues you need. Without `0xArchive-Version` the entries are under `symbols`; with `0xArchive-Version: 2026-10-01` the body is the standard envelope with the entries under `data`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.ListSymbols(new ListSymbolsRequest
    {
        Exchange = [Exchange0XarchiveSystemApi.Hyperliquid],
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type V1SymbolsResponse
}
catch (ApiException<ListSymbolsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSymbolsRequest](src/Xarchive0/Requests/SystemApi/ListSymbolsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1SymbolsResponse](src/Xarchive0/Models/AnyOf/V1SymbolsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListSymbolsError](src/Xarchive0/Errors/ListSymbolsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Web3Authentication

> Source: [Web3Authentication](src/Xarchive0/Api/Web3Authentication.cs)

<details>
<summary><code>Task&lt;Web3ChallengeResponse&gt; Web3Challenge(Web3ChallengeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a single-use SIWE (Sign-In with Ethereum) challenge message for existing-wallet sign-in, wallet key management, or paid x402 access. The nonce expires after 10 minutes. A challenge does not create a Free account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Web3Authentication.Web3Challenge(new Web3ChallengeOperationRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new Web3ChallengeRequest { Address = "some example string" },
    });
    // TODO: Handle 'response' of type Web3ChallengeResponse
}
catch (ApiException<Web3ChallengeError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Web3ChallengeOperationRequest](src/Xarchive0/Requests/Web3Authentication/Web3ChallengeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Web3ChallengeResponse](src/Xarchive0/Models/Web3ChallengeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[Web3ChallengeError](src/Xarchive0/Errors/Web3ChallengeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Web3KeysResponse&gt; Web3ListKeys(Web3ListKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all API keys belonging to the authenticated wallet. Requires a fresh SIWE challenge signed with `personal_sign` (EIP-191).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Web3Authentication.Web3ListKeys(new Web3ListKeysRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new Web3KeysRequest { Message = "some example string", Signature = "some example string" },
    });
    // TODO: Handle 'response' of type Web3KeysResponse
}
catch (ApiException<Web3ListKeysError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Web3ListKeysRequest](src/Xarchive0/Requests/Web3Authentication/Web3ListKeysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Web3KeysResponse](src/Xarchive0/Models/Web3KeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[Web3ListKeysError](src/Xarchive0/Errors/Web3ListKeysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Web3RevokeResponse&gt; Web3RevokeKey(Web3RevokeKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revoke a specific API key by its ID. Requires a fresh SIWE challenge signed with `personal_sign` (EIP-191).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Web3Authentication.Web3RevokeKey(new Web3RevokeKeyRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new Web3RevokeRequest
        {
            Message = "some example string",
            Signature = "some example string",
            KeyId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        },
    });
    // TODO: Handle 'response' of type Web3RevokeResponse
}
catch (ApiException<Web3RevokeKeyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Web3RevokeKeyRequest](src/Xarchive0/Requests/Web3Authentication/Web3RevokeKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Web3RevokeResponse](src/Xarchive0/Models/Web3RevokeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[Web3RevokeKeyError](src/Xarchive0/Errors/Web3RevokeKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Web3Signup(Web3SignupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compatibility tombstone for the retired wallet-only Free signup flow. This endpoint never creates an account or API key and always returns HTTP 410 with `wallet_free_signup_retired`. Create a standard Free account at https://0xarchive.io/signup, or use `/v1/web3/subscribe` for paid wallet access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Web3Authentication.Web3Signup(new Web3SignupRequest { XArchiveVersion0 = XArchiveVersion0._20261001 });
}
catch (ApiException<Web3SignupError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Web3SignupRequest](src/Xarchive0/Requests/Web3Authentication/Web3SignupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[Web3SignupError](src/Xarchive0/Errors/Web3SignupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Web3SubscribeResponse&gt; Web3Subscribe(Web3SubscribeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

x402-protected endpoint for purchasing 30-day Build or Pro access with USDC on Base. Unknown wallets receive an account and API key only after successful payment settlement. Existing disabled wallets are rejected before facilitator verification or settlement.

**Flow:**
1. POST with `{ "tier": "build" }` (no payment header) → Server returns 402 with payment details (amount, pay_to address, network)
2. Sign an EIP-712 `TransferWithAuthorization` (EIP-3009) on USDC Base for the specified amount
3. Build x402 v2 payment payload, base64-encode it, and retry with `payment-signature` header
4. Server verifies and settles payment via the facilitator → grants access → returns API key

No API key required. Payment establishes paid wallet access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Web3Authentication.Web3Subscribe(new Web3SubscribeOperationRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new Web3SubscribeRequest { Tier = Tier.Build },
    });
    // TODO: Handle 'response' of type Web3SubscribeResponse
}
catch (ApiException<Web3SubscribeError> ex)
{
    if (ex.Error.TryGetV1Web3Subscribe402ErrorWeb3Subscribe(out var error))
    {
        // TODO: Handle 'error' of type V1Web3Subscribe402ErrorWeb3Subscribe
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Web3SubscribeOperationRequest](src/Xarchive0/Requests/Web3Authentication/Web3SubscribeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Web3SubscribeResponse](src/Xarchive0/Models/Web3SubscribeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[Web3SubscribeError](src/Xarchive0/Errors/Web3SubscribeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Web3AuthResponse&gt; Web3Verify(Web3VerifyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify a signed SIWE message for an existing active wallet account, consume the single-use nonce, and set auth cookies for browser/session flows. Unknown wallets receive HTTP 403 with `wallet_account_required`; verification never creates a Free account. Standard Free signup is available at https://0xarchive.io/signup and paid wallet access at `/v1/web3/subscribe`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Web3Authentication.Web3Verify(new Web3VerifyOperationRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new Web3VerifyRequest { Message = "some example string", Signature = "some example string" },
    });
    // TODO: Handle 'response' of type Web3AuthResponse
}
catch (ApiException<Web3VerifyError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Web3VerifyOperationRequest](src/Xarchive0/Requests/Web3Authentication/Web3VerifyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Web3AuthResponse](src/Xarchive0/Models/Web3AuthResponse.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[Web3VerifyError](src/Xarchive0/Errors/Web3VerifyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksCatalogAndLimits

> Source: [WebhooksCatalogAndLimits](src/Xarchive0/Api/WebhooksCatalogAndLimits.cs)

<details>
<summary><code>Task&lt;ApiResponseWebhookLimits&gt; GetWebhookLimits(GetWebhookLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

What this plan allows for webhooks and what is currently in use: endpoints, subscriptions, watched wallets, today's delivery budget and how many subscriptions are paused. Free has no webhook delivery, so `included` is false and every cap is zero. Build allows 1 endpoint, 8 subscriptions, 2 watched wallets and 5,000 deliveries a day; Pro allows 4, 40, 15 and 50,000; Scale allows 12, 200, 50 and 500,000; Enterprise allows 100, 2,000, 250 and deliveries without a daily ceiling. The estimate and the dry-run stay available on every plan, so `preview_included` is always true. The delivery budget resets on its own and a paused subscription does not, which is why the paused count is reported here next to it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksCatalogAndLimits.GetWebhookLimits(new GetWebhookLimitsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookLimits
}
catch (ApiException<GetWebhookLimitsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookLimitsRequest](src/Xarchive0/Requests/WebhooksCatalogAndLimits/GetWebhookLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookLimits](src/Xarchive0/Models/ApiResponseWebhookLimits.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[GetWebhookLimitsError](src/Xarchive0/Errors/GetWebhookLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookEventTypeArray&gt; ListWebhookEventTypes(ListWebhookEventTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the served event catalog: one declaration per event type, carrying its scope, covered venues, accepted filters, tunable parameters, the metrics conditions may be written against, the operator vocabulary for each metric type, and the smallest occurrence the type reports. Subscriptions are validated against these declarations, so this is the authority on what a configuration may contain. Types marked `live: false` are published but do not yet accept subscriptions. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksCatalogAndLimits.ListWebhookEventTypes(new ListWebhookEventTypesRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookEventTypeArray
}
catch (ApiException<ListWebhookEventTypesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhookEventTypesRequest](src/Xarchive0/Requests/WebhooksCatalogAndLimits/ListWebhookEventTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookEventTypeArray](src/Xarchive0/Models/ApiResponseWebhookEventTypeArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListWebhookEventTypesError](src/Xarchive0/Errors/ListWebhookEventTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksDeliveries

> Source: [WebhooksDeliveries](src/Xarchive0/Api/WebhooksDeliveries.cs)

<details>
<summary><code>Task&lt;ApiResponseWebhookDeliveryArray&gt; ListWebhookDeliveries(ListWebhookDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The endpoint's delivery log, newest first, with the event payload as sent, the attempt count, the status your receiver returned and the timing of the last attempt. One event and one endpoint share a single record for their whole life, so a repeat delivery rewrites that record rather than adding another. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksDeliveries.ListWebhookDeliveries(new ListWebhookDeliveriesRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookDeliveryArray
}
catch (ApiException<ListWebhookDeliveriesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhookDeliveriesRequest](src/Xarchive0/Requests/WebhooksDeliveries/ListWebhookDeliveriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookDeliveryArray](src/Xarchive0/Models/ApiResponseWebhookDeliveryArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListWebhookDeliveriesError](src/Xarchive0/Errors/ListWebhookDeliveriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookRedelivery&gt; RedeliverWebhookDelivery(RedeliverWebhookDeliveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queue a delivery that has already been attempted for another attempt. The delivery and event identifiers are unchanged, so a receiver that already processed the event can deduplicate on the event identifier. The record is reset in place: the retry window and the attempt counter start again from now, and the previous attempt's status, error and timing are cleared, so the log entry then describes the repeat rather than the original failure. If the delivery's endpoint is switched off the request is refused rather than queued, because nothing would be sent. A repeat delivery is a real signed delivery, so it counts against today's delivery budget, and it is refused on a plan without webhook delivery or once that budget is spent. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksDeliveries.RedeliverWebhookDelivery(new RedeliverWebhookDeliveryRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookRedelivery
}
catch (ApiException<RedeliverWebhookDeliveryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RedeliverWebhookDeliveryRequest](src/Xarchive0/Requests/WebhooksDeliveries/RedeliverWebhookDeliveryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookRedelivery](src/Xarchive0/Models/ApiResponseWebhookRedelivery.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[RedeliverWebhookDeliveryError](src/Xarchive0/Errors/RedeliverWebhookDeliveryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksEndpoints

> Source: [WebhooksEndpoints](src/Xarchive0/Api/WebhooksEndpoints.cs)

<details>
<summary><code>Task&lt;ApiResponseWebhookEndpointCreated&gt; CreateWebhookEndpoint(CreateWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Register an HTTPS destination and get its signing secret. The secret is returned in this response and in a rotation, and nowhere else, so store it now. Destinations that resolve to a private or internal address are refused, at creation and again on every delivery. A plan without webhook delivery, or one already at its endpoint cap, is refused with the reason and the way forward. Authenticate with an API key or a signed-in dashboard session. Costs no credits. Deliveries are signed with the secret in the `0xa-signature` header (see the `delivery` callback).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksEndpoints.CreateWebhookEndpoint(new CreateWebhookEndpointRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new WebhookEndpointCreateRequest { Url = "https://example.com" },
    });
    // TODO: Handle 'response' of type ApiResponseWebhookEndpointCreated
}
catch (ApiException<CreateWebhookEndpointError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookEndpointRequest](src/Xarchive0/Requests/WebhooksEndpoints/CreateWebhookEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookEndpointCreated](src/Xarchive0/Models/ApiResponseWebhookEndpointCreated.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[CreateWebhookEndpointError](src/Xarchive0/Errors/CreateWebhookEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookAck&gt; DeleteWebhookEndpoint(DeleteWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove a delivery destination and every subscription pointing at it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksEndpoints.DeleteWebhookEndpoint(new DeleteWebhookEndpointRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookAck
}
catch (ApiException<DeleteWebhookEndpointError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookEndpointRequest](src/Xarchive0/Requests/WebhooksEndpoints/DeleteWebhookEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookAck](src/Xarchive0/Models/ApiResponseWebhookAck.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[DeleteWebhookEndpointError](src/Xarchive0/Errors/DeleteWebhookEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookAck&gt; EnableWebhookEndpoint(EnableWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put an endpoint back into service after you switched it off, or after a long run of failed deliveries switched it off for you. Deliveries resume on the next matching event; nothing that happened while it was off is replayed. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksEndpoints.EnableWebhookEndpoint(new EnableWebhookEndpointRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookAck
}
catch (ApiException<EnableWebhookEndpointError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableWebhookEndpointRequest](src/Xarchive0/Requests/WebhooksEndpoints/EnableWebhookEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookAck](src/Xarchive0/Models/ApiResponseWebhookAck.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[EnableWebhookEndpointError](src/Xarchive0/Errors/EnableWebhookEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookEndpointArray&gt; ListWebhookEndpoints(ListWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Your delivery destinations, oldest first. The signing secret is never returned here: it is shown once when an endpoint is created and again when it is rotated. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksEndpoints.ListWebhookEndpoints(new ListWebhookEndpointsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookEndpointArray
}
catch (ApiException<ListWebhookEndpointsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhookEndpointsRequest](src/Xarchive0/Requests/WebhooksEndpoints/ListWebhookEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookEndpointArray](src/Xarchive0/Models/ApiResponseWebhookEndpointArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListWebhookEndpointsError](src/Xarchive0/Errors/ListWebhookEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookEndpointSecret&gt; RotateWebhookEndpointSecret(RotateWebhookEndpointSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Issue a new signing secret for the endpoint and return it. The previous secret keeps verifying for 24 hours, so a receiver can accept both while it rolls over. This and endpoint creation are the only responses that carry a secret. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksEndpoints.RotateWebhookEndpointSecret(new RotateWebhookEndpointSecretRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookEndpointSecret
}
catch (ApiException<RotateWebhookEndpointSecretError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RotateWebhookEndpointSecretRequest](src/Xarchive0/Requests/WebhooksEndpoints/RotateWebhookEndpointSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookEndpointSecret](src/Xarchive0/Models/ApiResponseWebhookEndpointSecret.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[RotateWebhookEndpointSecretError](src/Xarchive0/Errors/RotateWebhookEndpointSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookDeliveryQueued&gt; TestWebhookEndpoint(TestWebhookEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queue a `webhook.test` event to the endpoint so you can confirm your receiver and your signature verification work end to end. The delivery appears in the endpoint's delivery log like any other. It is a real signed delivery, so it is priced like one: it counts against today's delivery budget, and it is refused on a plan without webhook delivery or once that budget is spent. A refusal here never pauses a subscription. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksEndpoints.TestWebhookEndpoint(new TestWebhookEndpointRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookDeliveryQueued
}
catch (ApiException<TestWebhookEndpointError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestWebhookEndpointRequest](src/Xarchive0/Requests/WebhooksEndpoints/TestWebhookEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookDeliveryQueued](src/Xarchive0/Models/ApiResponseWebhookDeliveryQueued.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[TestWebhookEndpointError](src/Xarchive0/Errors/TestWebhookEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksPreviews

> Source: [WebhooksPreviews](src/Xarchive0/Api/WebhooksPreviews.cs)

<details>
<summary><code>Task&lt;ApiResponseWebhookDryRun&gt; DryRunWebhookSubscription(DryRunWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Which occurrences in the last `lookback_s` seconds would this configuration have delivered? The configuration is validated and normalised exactly as a create, then evaluated against recent history. Nothing is stored and no delivery is sent. Available for `account.fill`, `account.transfer` and `market.liquidation`; another type is refused with the list of the ones that work. An address scoped type needs at least one watched wallet to report on. Authenticate with an API key or a signed-in dashboard session. Available on every plan, including Free, and metered like the market data it returns. At most six estimates and dry-runs a minute per account, shared between the two.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksPreviews.DryRunWebhookSubscription(new DryRunWebhookSubscriptionRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new WebhookDryRunRequest { EventType = "some example string" },
    });
    // TODO: Handle 'response' of type ApiResponseWebhookDryRun
}
catch (ApiException<DryRunWebhookSubscriptionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DryRunWebhookSubscriptionRequest](src/Xarchive0/Requests/WebhooksPreviews/DryRunWebhookSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookDryRun](src/Xarchive0/Models/ApiResponseWebhookDryRun.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[DryRunWebhookSubscriptionError](src/Xarchive0/Errors/DryRunWebhookSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookEstimate&gt; EstimateWebhookSubscription(EstimateWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

How often would this configuration have fired over the last `lookback_days`? Returns the total, a count per day of the window, the median and busiest day, the distribution of the event's primary metric, a ladder of what the daily rate would be at other thresholds, and a sample of real matches, so a threshold can be chosen against history rather than guessed. The configuration is validated and normalised exactly as a create. Nothing is stored and no delivery is sent. Available for `account.fill`, `account.transfer`, `account.liquidated`, `market.liquidation`, `market.pga_payment`, `hip4.settlement`, `market.liquidation_burst`, `market.oi_delta`, `oracle.jump` and `market.funding_flip`; another type is refused with the list of the ones that work. An address scoped type needs at least one watched wallet to report on. Authenticate with an API key or a signed-in dashboard session. Available on every plan, including Free, and metered like the market data it returns. At most six estimates and dry-runs a minute per account, shared between the two.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksPreviews.EstimateWebhookSubscription(new EstimateWebhookSubscriptionRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new WebhookEstimateRequest { EventType = "some example string" },
    });
    // TODO: Handle 'response' of type ApiResponseWebhookEstimate
}
catch (ApiException<EstimateWebhookSubscriptionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EstimateWebhookSubscriptionRequest](src/Xarchive0/Requests/WebhooksPreviews/EstimateWebhookSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookEstimate](src/Xarchive0/Models/ApiResponseWebhookEstimate.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[EstimateWebhookSubscriptionError](src/Xarchive0/Errors/EstimateWebhookSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksSubscriptions

> Source: [WebhooksSubscriptions](src/Xarchive0/Api/WebhooksSubscriptions.cs)

<details>
<summary><code>Task&lt;ApiResponseWebhookSubscription&gt; CreateWebhookSubscription(CreateWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Subscribe an endpoint to an event type. The configuration is checked against the event type's catalog declaration before anything is stored, so an unknown key, an undeclared parameter, an out of range value or a condition on a metric the event does not carry is refused rather than quietly dropped. The endpoint must be one of yours. Addresses used in the configuration must already be on your watched list. A plan without webhook delivery, or one already at its subscription cap, is refused with the reason and the way forward. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksSubscriptions.CreateWebhookSubscription(new CreateWebhookSubscriptionRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new WebhookSubscriptionCreateRequest
        {
            EndpointId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            EventType = "some example string",
        },
    });
    // TODO: Handle 'response' of type ApiResponseWebhookSubscription
}
catch (ApiException<CreateWebhookSubscriptionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookSubscriptionRequest](src/Xarchive0/Requests/WebhooksSubscriptions/CreateWebhookSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookSubscription](src/Xarchive0/Models/ApiResponseWebhookSubscription.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[CreateWebhookSubscriptionError](src/Xarchive0/Errors/CreateWebhookSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookAck&gt; DeleteWebhookSubscription(DeleteWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove a rule. Its endpoint and any other rule pointing at it are untouched. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksSubscriptions.DeleteWebhookSubscription(new DeleteWebhookSubscriptionRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookAck
}
catch (ApiException<DeleteWebhookSubscriptionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookSubscriptionRequest](src/Xarchive0/Requests/WebhooksSubscriptions/DeleteWebhookSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookAck](src/Xarchive0/Models/ApiResponseWebhookAck.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[DeleteWebhookSubscriptionError](src/Xarchive0/Errors/DeleteWebhookSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookSubscriptionArray&gt; ListWebhookSubscriptions(ListWebhookSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Your rules across every endpoint, with their configuration and their pause state. A paused rule also carries `pause_message`, which says why it is paused and what clears it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksSubscriptions.ListWebhookSubscriptions(new ListWebhookSubscriptionsRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookSubscriptionArray
}
catch (ApiException<ListWebhookSubscriptionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhookSubscriptionsRequest](src/Xarchive0/Requests/WebhooksSubscriptions/ListWebhookSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookSubscriptionArray](src/Xarchive0/Models/ApiResponseWebhookSubscriptionArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListWebhookSubscriptionsError](src/Xarchive0/Errors/ListWebhookSubscriptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookSubscriptionResumeAll&gt; ResumeAllWebhookSubscriptions(ResumeAllWebhookSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put every paused rule on the account back into service in one call. The daily delivery limit is counted per account while the pause is written per rule, so one busy rule can pause all of them; this is how an account comes back without a call per rule. Nothing is buffered while a rule is paused, so the response hands back the window that was missed instead of replaying it. If nothing is paused, nothing changes and the response says so. If resuming would be undone within seconds, because the plan has no webhook delivery or today's budget is already spent, the request is refused with the reason rather than granted and reversed. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksSubscriptions.ResumeAllWebhookSubscriptions(
        new ResumeAllWebhookSubscriptionsRequest { XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseWebhookSubscriptionResumeAll
}
catch (ApiException<ResumeAllWebhookSubscriptionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeAllWebhookSubscriptionsRequest](src/Xarchive0/Requests/WebhooksSubscriptions/ResumeAllWebhookSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookSubscriptionResumeAll](src/Xarchive0/Models/ApiResponseWebhookSubscriptionResumeAll.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ResumeAllWebhookSubscriptionsError](src/Xarchive0/Errors/ResumeAllWebhookSubscriptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookSubscriptionResume&gt; ResumeWebhookSubscription(ResumeWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put one paused rule back into service. Nothing is buffered while a rule is paused, so the response hands back the window that was missed, how much of it was counted and what can be re-read from the REST routes, instead of replaying it. A rule that is already serving is left exactly as it is, with `gap` null. If resuming would be undone within seconds, because the plan has no webhook delivery or today's budget is already spent, the request is refused with the reason rather than granted and reversed. Your own on and off switch is never touched by a resume. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksSubscriptions.ResumeWebhookSubscription(new ResumeWebhookSubscriptionRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
    });
    // TODO: Handle 'response' of type ApiResponseWebhookSubscriptionResume
}
catch (ApiException<ResumeWebhookSubscriptionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeWebhookSubscriptionRequest](src/Xarchive0/Requests/WebhooksSubscriptions/ResumeWebhookSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookSubscriptionResume](src/Xarchive0/Models/ApiResponseWebhookSubscriptionResume.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ResumeWebhookSubscriptionError](src/Xarchive0/Errors/ResumeWebhookSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookSubscription&gt; UpdateWebhookSubscription(UpdateWebhookSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Edit a rule in place. A configuration you send replaces the stored one and is validated exactly as it was at create; `enabled` switches the rule on or off without touching its configuration. A field you leave out is left alone. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksSubscriptions.UpdateWebhookSubscription(new UpdateWebhookSubscriptionRequest
    {
        Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new WebhookSubscriptionUpdateRequest(),
    });
    // TODO: Handle 'response' of type ApiResponseWebhookSubscription
}
catch (ApiException<UpdateWebhookSubscriptionError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWebhookSubscriptionRequest](src/Xarchive0/Requests/WebhooksSubscriptions/UpdateWebhookSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookSubscription](src/Xarchive0/Models/ApiResponseWebhookSubscription.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[UpdateWebhookSubscriptionError](src/Xarchive0/Errors/UpdateWebhookSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksWatchedAddresses

> Source: [WebhooksWatchedAddresses](src/Xarchive0/Api/WebhooksWatchedAddresses.cs)

<details>
<summary><code>Task&lt;ApiResponseWebhookWatchedAddress&gt; AddWebhookWatchedAddress(AddWebhookWatchedAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a wallet so address scoped event types can report on it. Adding a wallet that is already watched changes nothing and does not count against the cap again. Hyperliquid bridge system addresses are refused, because such an address is a counterparty to every bridge movement of its token rather than an account. A plan without webhook delivery, or one already at its watched wallet cap, is refused with the reason and the way forward. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksWatchedAddresses.AddWebhookWatchedAddress(new AddWebhookWatchedAddressRequest
    {
        XArchiveVersion0 = XArchiveVersion0._20261001,
        Body = new WebhookWatchedAddressCreateRequest { Address = "some example string" },
    });
    // TODO: Handle 'response' of type ApiResponseWebhookWatchedAddress
}
catch (ApiException<AddWebhookWatchedAddressError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddWebhookWatchedAddressRequest](src/Xarchive0/Requests/WebhooksWatchedAddresses/AddWebhookWatchedAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookWatchedAddress](src/Xarchive0/Models/ApiResponseWebhookWatchedAddress.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[AddWebhookWatchedAddressError](src/Xarchive0/Errors/AddWebhookWatchedAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookAck&gt; DeleteWebhookWatchedAddress(DeleteWebhookWatchedAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stop watching a wallet. Subscriptions that named it keep their stored configuration, so remove the address from those rules too if you no longer want them to reference it. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksWatchedAddresses.DeleteWebhookWatchedAddress(
        new DeleteWebhookWatchedAddressRequest
        {
            Id = Guid.Parse("3c1f0a52-8d6b-4f0e-9b1a-6f2c4d8e9a10"),
            XArchiveVersion0 = XArchiveVersion0._20261001,
        });
    // TODO: Handle 'response' of type ApiResponseWebhookAck
}
catch (ApiException<DeleteWebhookWatchedAddressError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookWatchedAddressRequest](src/Xarchive0/Requests/WebhooksWatchedAddresses/DeleteWebhookWatchedAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookAck](src/Xarchive0/Models/ApiResponseWebhookAck.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[DeleteWebhookWatchedAddressError](src/Xarchive0/Errors/DeleteWebhookWatchedAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiResponseWebhookWatchedAddressArray&gt; ListWebhookWatchedAddresses(ListWebhookWatchedAddressesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The wallets address scoped event types report on, with the number of wallets this plan allows. Authenticate with an API key or a signed-in dashboard session. Costs no credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksWatchedAddresses.ListWebhookWatchedAddresses(
        new ListWebhookWatchedAddressesRequest { XArchiveVersion0 = XArchiveVersion0._20261001 });
    // TODO: Handle 'response' of type ApiResponseWebhookWatchedAddressArray
}
catch (ApiException<ListWebhookWatchedAddressesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhookWatchedAddressesRequest](src/Xarchive0/Requests/WebhooksWatchedAddresses/ListWebhookWatchedAddressesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiResponseWebhookWatchedAddressArray](src/Xarchive0/Models/ApiResponseWebhookWatchedAddressArray.cs)</code>

**OnError**: <code>[ApiException](src/Xarchive0/Core/Exceptions/ApiException.cs)&lt;[ListWebhookWatchedAddressesError](src/Xarchive0/Errors/ListWebhookWatchedAddressesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

