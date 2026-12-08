using System.Net.Http;
using Xarchive0.Api;
using Xarchive0.Core;
using Xarchive0.Core.Configuration;
using Xarchive0.Core.Logging;
using Xarchive0.Core.Models;

namespace Xarchive0;

/// <summary>
/// Operations tagged Data Quality across 2 of this provider's published API definitions: 0xarchive-openapi_2.json, 0xarchive-openapi.json. Each path carries the servers of the definition it was published in.
/// </summary>
public sealed class Xarchive0Client
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public Xarchive0Client(HttpClient httpClient, Xarchive0ClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "Xarchive0Client/1.16.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.16.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("XARCHIVE0_LOG"),
            "Xarchive0Client",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// Data quality monitoring: system status, coverage, incidents, latency, and SLA metrics. Every data quality route requires an API key.
    /// </summary>
    public DataQuality DataQuality => field ??= new DataQuality(_rawClient, _server, _auth);

    public Hip3Liquidations Hip3Liquidations => field ??= new Hip3Liquidations(_rawClient, _server, _auth);

    public Hip3Orders Hip3Orders => field ??= new Hip3Orders(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 market breadth: the percentage of eligible instruments above their current UTC-session VWAP (every plan), and above their n-day moving average (Build, Pro, Scale and Enterprise plans).
    /// </summary>
    public Hip3BuilderPerpsBreadth Hip3BuilderPerpsBreadth =>
        field ??= new Hip3BuilderPerpsBreadth(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 Builder Perps OHLCV candle data. Intervals: 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w. Coverage is symbol-specific; verify the selected market before choosing a time range.
    /// </summary>
    public Hip3BuilderPerpsCandles Hip3BuilderPerpsCandles =>
        field ??= new Hip3BuilderPerpsCandles(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 convenience endpoints: freshness, summary, and price history.
    /// </summary>
    public Hip3BuilderPerpsConvenience Hip3BuilderPerpsConvenience =>
        field ??= new Hip3BuilderPerpsConvenience(_rawClient, _server, _auth);

    /// <summary>
    /// Full-depth aggregated L2 order book snapshots, checkpoint history, and diffs for HIP-3 builder perps derived from L4 data. Full-depth checkpoints and diffs where available.
    /// </summary>
    public Hip3BuilderPerpsFullDepthL2OrderBook Hip3BuilderPerpsFullDepthL2OrderBook =>
        field ??= new Hip3BuilderPerpsFullDepthL2OrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 Builder Perps funding rate history. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.funding</c> before choosing a time range.
    /// </summary>
    public Hip3BuilderPerpsFunding Hip3BuilderPerpsFunding =>
        field ??= new Hip3BuilderPerpsFunding(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 Builder Perps instrument discovery. Use this route with <c>/v1/symbols</c> <c>coverage_by_type</c> to resolve the current inventory and schema-specific dates.
    /// </summary>
    public Hip3BuilderPerpsInstruments Hip3BuilderPerpsInstruments =>
        field ??= new Hip3BuilderPerpsInstruments(_rawClient, _server, _auth);

    /// <summary>
    /// Individual order-level (L4) orderbook data for HIP-3 builder perps.
    /// </summary>
    public Hip3BuilderPerpsL4OrderBook Hip3BuilderPerpsL4OrderBook =>
        field ??= new Hip3BuilderPerpsL4OrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 Builder Perps liquidation-related fills. Coverage is symbol-specific; verify the selected market before choosing a time range.
    /// </summary>
    public Hip3BuilderPerpsLiquidations Hip3BuilderPerpsLiquidations =>
        field ??= new Hip3BuilderPerpsLiquidations(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 Builder Perps historical open interest data. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.oi</c> before choosing a time range.
    /// </summary>
    public Hip3BuilderPerpsOpenInterest Hip3BuilderPerpsOpenInterest =>
        field ??= new Hip3BuilderPerpsOpenInterest(_rawClient, _server, _auth);

    public Hip3BuilderPerpsOracle Hip3BuilderPerpsOracle =>
        field ??= new Hip3BuilderPerpsOracle(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 Builder Perps venue-native L2 order book snapshots. Native Hyperliquid source snapshots are capped at 20 levels per side; use the full-depth L2 routes for full-depth aggregated L2.
    /// </summary>
    public Hip3BuilderPerpsOrderBook Hip3BuilderPerpsOrderBook =>
        field ??= new Hip3BuilderPerpsOrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Order lifecycle events for HIP-3 builder perps.
    /// </summary>
    public Hip3BuilderPerpsOrders Hip3BuilderPerpsOrders =>
        field ??= new Hip3BuilderPerpsOrders(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 builder perpetual positions by wallet address, optionally scoped to one dex: current and as-of positions, account summaries per dex, hourly history, the position change log, the funding each position paid or received, and market-wide listings. Change log from October 13, 2025; hourly history from June 7, 2026 18:00 UTC (later for some dexes); funding payments from October 13, 2025 13:00 UTC; live snapshots every 5 minutes.
    /// </summary>
    public Hip3BuilderPerpsPositions Hip3BuilderPerpsPositions =>
        field ??= new Hip3BuilderPerpsPositions(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-3 Builder Perps historical trade/fill data. Coverage is symbol-specific; inspect <c>/v1/symbols</c> <c>coverage_by_type.trades</c> before choosing a time range.
    /// </summary>
    public Hip3BuilderPerpsTrades Hip3BuilderPerpsTrades =>
        field ??= new Hip3BuilderPerpsTrades(_rawClient, _server, _auth);

    /// <summary>
    /// Wallet behavioral metrics for HIP-3 builder perps: per-wallet profiles and filtered wallet lists.
    /// </summary>
    public Hip3BuilderPerpsWallets Hip3BuilderPerpsWallets =>
        field ??= new Hip3BuilderPerpsWallets(_rawClient, _server, _auth);

    /// <summary>
    /// OHLCV candles for HIP-4 outcome sides. Prices are implied probabilities (0..1); quote_volume in USDH.
    /// </summary>
    public Hip4OutcomesCandles Hip4OutcomesCandles => field ??= new Hip4OutcomesCandles(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-4 convenience endpoints: freshness, summary, and price history. <c>mark_price</c> for HIP-4 is an implied probability in [0,1], not a USD price.
    /// </summary>
    public Hip4OutcomesConvenience Hip4OutcomesConvenience =>
        field ??= new Hip4OutcomesConvenience(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-4 per-side instrument discovery (one row per <c>#N</c> coin). Each outcome has two sides: side 0 (Yes) and side 1 (No). Coins are <c>#</c>-prefixed. Data from May 2026.
    /// </summary>
    public Hip4OutcomesInstruments Hip4OutcomesInstruments =>
        field ??= new Hip4OutcomesInstruments(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-4 outcome markets per-side open interest history. Display/paired/parity aggregates live on the <c>/outcomes/{outcome_id}</c> detail endpoint, not here. Data from May 2026.
    /// </summary>
    public Hip4OutcomesOpenInterest Hip4OutcomesOpenInterest =>
        field ??= new Hip4OutcomesOpenInterest(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-4 outcome markets L2 and L4 order book snapshots and diffs. Coins are referenced by numeric id (0, 1, 10, 11, ...); the <c>#</c>-prefixed form is also accepted. Data from May 2026.
    /// </summary>
    public Hip4OutcomesOrderBook Hip4OutcomesOrderBook =>
        field ??= new Hip4OutcomesOrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Order lifecycle events for HIP-4 outcome markets: placements, cancellations, fills, and TP/SL triggers.
    /// </summary>
    public Hip4OutcomesOrders Hip4OutcomesOrders => field ??= new Hip4OutcomesOrders(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-4 outcome market discovery (one row per outcome, both sides combined). Use these to enumerate live and settled binary outcome markets. Data from May 2026.
    /// </summary>
    public Hip4OutcomesOutcomes Hip4OutcomesOutcomes => field ??= new Hip4OutcomesOutcomes(_rawClient, _server, _auth);

    public Hip4OutcomesQuestions Hip4OutcomesQuestions =>
        field ??= new Hip4OutcomesQuestions(_rawClient, _server, _auth);

    /// <summary>
    /// HIP-4 outcome markets historical trade/fill data. Data from May 2026.
    /// </summary>
    public Hip4OutcomesTrades Hip4OutcomesTrades => field ??= new Hip4OutcomesTrades(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid core perpetual breadth: the percentage of eligible instruments above their current UTC-session VWAP (every plan; namespace maps are always empty), and above their n-day moving average (Build, Pro, Scale and Enterprise plans).
    /// </summary>
    public HyperliquidBreadth HyperliquidBreadth => field ??= new HyperliquidBreadth(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid OHLCV candle data. Intervals: 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w.
    /// </summary>
    public HyperliquidCandles HyperliquidCandles => field ??= new HyperliquidCandles(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid convenience endpoints: freshness, summary, and price history.
    /// </summary>
    public HyperliquidConvenience HyperliquidConvenience =>
        field ??= new HyperliquidConvenience(_rawClient, _server, _auth);

    /// <summary>
    /// Full-depth aggregated L2 order book snapshots, checkpoint history, and diffs for Hyperliquid perpetuals derived from L4 data. Full-depth checkpoints and diffs where available.
    /// </summary>
    public HyperliquidFullDepthL2OrderBook HyperliquidFullDepthL2OrderBook =>
        field ??= new HyperliquidFullDepthL2OrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid funding rate history. Data from May 2023.
    /// </summary>
    public HyperliquidFunding HyperliquidFunding => field ??= new HyperliquidFunding(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid available trading instruments and their specifications. Authenticated inventory contains 232 core perpetual rows.
    /// </summary>
    public HyperliquidInstruments HyperliquidInstruments =>
        field ??= new HyperliquidInstruments(_rawClient, _server, _auth);

    /// <summary>
    /// Individual resting-order (L4) book state for Hyperliquid perpetuals, including price, size, order ID, wallet attribution, queue priority, diffs, and checkpoints.
    /// </summary>
    public HyperliquidL4OrderBook HyperliquidL4OrderBook =>
        field ??= new HyperliquidL4OrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid liquidation events with user attribution. Served from December 22, 2025; older rows exist but are not served.
    /// </summary>
    public HyperliquidLiquidations HyperliquidLiquidations =>
        field ??= new HyperliquidLiquidations(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid historical open interest and market context data. Data from May 2023.
    /// </summary>
    public HyperliquidOpenInterest HyperliquidOpenInterest =>
        field ??= new HyperliquidOpenInterest(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid venue-native L2 order book snapshots. Native Hyperliquid source snapshots are capped at 20 levels per side; use the full-depth L2 routes for full-depth aggregated L2.
    /// </summary>
    public HyperliquidOrderBook HyperliquidOrderBook => field ??= new HyperliquidOrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Order lifecycle events for Hyperliquid perpetuals: placements, cancellations, fills, and TP/SL triggers.
    /// </summary>
    public HyperliquidOrders HyperliquidOrders => field ??= new HyperliquidOrders(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid core perpetual positions by wallet address: current and as-of positions, account summaries, hourly history, the position change log, the funding each position paid or received, and market-wide listings. Change log from May 25, 2025 15:00 UTC; hourly history from June 7, 2026 18:00 UTC; funding payments from September 27, 2025 10:00 UTC; live snapshots every 5 minutes.
    /// </summary>
    public HyperliquidPositions HyperliquidPositions => field ??= new HyperliquidPositions(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid historical trade/fill data with full execution details. Data from April 2023.
    /// </summary>
    public HyperliquidTrades HyperliquidTrades => field ??= new HyperliquidTrades(_rawClient, _server, _auth);

    /// <summary>
    /// Wallet behavioral metrics for Hyperliquid perpetuals: per-wallet profiles and filtered wallet lists.
    /// </summary>
    public HyperliquidWallets HyperliquidWallets => field ??= new HyperliquidWallets(_rawClient, _server, _auth);

    /// <summary>
    /// Hyperliquid Spot pair, order book, trade, reconstruction, TWAP, and freshness routes.
    /// </summary>
    public HyperliquidSpot HyperliquidSpot => field ??= new HyperliquidSpot(_rawClient, _server, _auth);

    /// <summary>
    /// OHLCV candles for spot pairs (1m base, rolled up on demand).
    /// </summary>
    public HyperliquidSpotCandles HyperliquidSpotCandles =>
        field ??= new HyperliquidSpotCandles(_rawClient, _server, _auth);

    public HyperliquidSpotOrderBook HyperliquidSpotOrderBook =>
        field ??= new HyperliquidSpotOrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Deprecated endpoints that default to Hyperliquid. Use the exchange-specific endpoints (<c>/v1/hyperliquid/*</c>, <c>/v1/lighter/*</c>, <c>/v1/hyperliquid/hip3/*</c>) instead.
    /// </summary>
    public Legacy Legacy => field ??= new Legacy(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter OHLCV candle data. Intervals: 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w. Data from August 2025.
    /// </summary>
    public LighterCandles LighterCandles => field ??= new LighterCandles(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter convenience endpoints: freshness, summary, and price history.
    /// </summary>
    public LighterConvenience LighterConvenience => field ??= new LighterConvenience(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter funding rate history. Data from August 2025.
    /// </summary>
    public LighterFunding LighterFunding => field ??= new LighterFunding(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter available trading instruments and their specifications.
    /// </summary>
    public LighterInstruments LighterInstruments => field ??= new LighterInstruments(_rawClient, _server, _auth);

    /// <summary>
    /// Individual order-level (L3) orderbook data for Lighter. Data from March 2026.
    /// </summary>
    public LighterL3OrderBook LighterL3OrderBook => field ??= new LighterL3OrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter liquidation events and aggregated liquidation volume from the start of live capture.
    /// </summary>
    public LighterLiquidations LighterLiquidations => field ??= new LighterLiquidations(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter historical open interest data. Data from August 2025.
    /// </summary>
    public LighterOpenInterest LighterOpenInterest => field ??= new LighterOpenInterest(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter L2 order book snapshots with configurable granularity. Checkpoint history starts January 29, 2026; 30s/10s/1s start January 30, 2026; tick reconstruction available.
    /// </summary>
    public LighterOrderBook LighterOrderBook => field ??= new LighterOrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter mainnet account positions by account index: current and as-of positions, hourly history, the position change log, market-wide listings, and an L1 address resolver. Change log and hourly history from January 17, 2025; live snapshots every 2 minutes.
    /// </summary>
    public LighterPositions LighterPositions => field ??= new LighterPositions(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter historical fill data across more than 200 markets. Served history begins January 17, 2025, with exact starts varying by market.
    /// </summary>
    public LighterTrades LighterTrades => field ??= new LighterTrades(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain OHLCV candles derived from canonical trades from June 26, 2026. Intervals: 1m, 5m, 15m, 30m, 1h, 4h, 1d, 1w. The route answers with an error until candles are enabled for this deployment.
    /// </summary>
    public LighterOnRobinhoodChainCandles LighterOnRobinhoodChainCandles =>
        field ??= new LighterOnRobinhoodChainCandles(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain convenience endpoints: freshness, summary, and price history.
    /// </summary>
    public LighterOnRobinhoodChainConvenience LighterOnRobinhoodChainConvenience =>
        field ??= new LighterOnRobinhoodChainConvenience(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain funding rate history for perpetual markets from August 22, 2026 18:43 UTC.
    /// </summary>
    public LighterOnRobinhoodChainFunding LighterOnRobinhoodChainFunding =>
        field ??= new LighterOnRobinhoodChainFunding(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain is the second Lighter deployment: 84 USDG-quoted markets, 57 perpetuals and 27 spot. Perpetual symbols are uppercase (BTC); spot pairs are dashed (AAPL-USDG). Symbols can match Lighter mainnet symbols but name different markets.
    /// </summary>
    public LighterOnRobinhoodChainInstruments LighterOnRobinhoodChainInstruments =>
        field ??= new LighterOnRobinhoodChainInstruments(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain liquidation events and aggregated liquidation volume from June 26, 2026 20:10:26 UTC. Rows from before live capture began on August 22, 2026 carry <c>source: "bucket"</c> and an empty <c>raw_json</c>, and live-captured rows carry <c>source: "ws"</c> and the venue's raw JSON. The earlier rows were backfilled from the venue's finalized export.
    /// </summary>
    public LighterOnRobinhoodChainLiquidations LighterOnRobinhoodChainLiquidations =>
        field ??= new LighterOnRobinhoodChainLiquidations(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain open interest for perpetual markets from August 22, 2026 18:43 UTC.
    /// </summary>
    public LighterOnRobinhoodChainOpenInterest LighterOnRobinhoodChainOpenInterest =>
        field ??= new LighterOnRobinhoodChainOpenInterest(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain L2 order book snapshots and history from August 22, 2026 18:43 UTC. L3 order-level data is not captured on this deployment.
    /// </summary>
    public LighterOnRobinhoodChainOrderBook LighterOnRobinhoodChainOrderBook =>
        field ??= new LighterOnRobinhoodChainOrderBook(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain account positions by account index: current and as-of positions, hourly history, the position change log, and market-wide listings. Change log and hourly history from June 26, 2026; live snapshots every 2 minutes. Quoted and settled in USDG.
    /// </summary>
    public LighterOnRobinhoodChainPositions LighterOnRobinhoodChainPositions =>
        field ??= new LighterOnRobinhoodChainPositions(_rawClient, _server, _auth);

    /// <summary>
    /// Lighter on Robinhood Chain trade history from the venue launch on June 26, 2026 20:10:26 UTC. History is canonical up to <c>meta.finalized_through</c>, about a day behind; <c>/recent</c> serves the preliminary tier.
    /// </summary>
    public LighterOnRobinhoodChainTrades LighterOnRobinhoodChainTrades =>
        field ??= new LighterOnRobinhoodChainTrades(_rawClient, _server, _auth);

    /// <summary>
    /// Health checks and system status
    /// </summary>
    public SystemApi SystemApi => field ??= new SystemApi(_rawClient, _server);

    /// <summary>
    /// SIWE authentication for existing wallet accounts and autonomous paid wallet access via x402. Standard Free accounts are created through the browser signup flow.
    /// </summary>
    public Web3Authentication Web3Authentication => field ??= new Web3Authentication(_rawClient, _server);

    /// <summary>
    /// The served webhook event catalog and what a plan allows. Read these before creating anything: the catalog is what a subscription is validated against, and the limits report is read from the same place the caps are enforced from.
    /// </summary>
    public WebhooksCatalogAndLimits WebhooksCatalogAndLimits =>
        field ??= new WebhooksCatalogAndLimits(_rawClient, _server, _auth);

    /// <summary>
    /// The delivery log for an endpoint, and repeating a delivery that has already been attempted.
    /// </summary>
    public WebhooksDeliveries WebhooksDeliveries => field ??= new WebhooksDeliveries(_rawClient, _server, _auth);

    /// <summary>
    /// Delivery destinations, their signing secrets and their health. A secret is returned when an endpoint is created and when it is rotated, and never on a list.
    /// </summary>
    public WebhooksEndpoints WebhooksEndpoints => field ??= new WebhooksEndpoints(_rawClient, _server, _auth);

    /// <summary>
    /// Evaluate a would-be subscription against history before creating it. Nothing is stored and no delivery is sent. Available on every plan, including Free.
    /// </summary>
    public WebhooksPreviews WebhooksPreviews => field ??= new WebhooksPreviews(_rawClient, _server, _auth);

    /// <summary>
    /// Rules: one event type and one configuration delivered to one endpoint, including the pause state a rule carries and the routes that clear it.
    /// </summary>
    public WebhooksSubscriptions WebhooksSubscriptions =>
        field ??= new WebhooksSubscriptions(_rawClient, _server, _auth);

    /// <summary>
    /// Wallets that address scoped event types report on. Only a wallet on this list may be named in a subscription configuration.
    /// </summary>
    public WebhooksWatchedAddresses WebhooksWatchedAddresses =>
        field ??= new WebhooksWatchedAddresses(_rawClient, _server, _auth);
}
