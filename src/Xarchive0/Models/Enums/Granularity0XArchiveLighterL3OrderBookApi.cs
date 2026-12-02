using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Granularity0XArchiveLighterL3OrderBookApi>))]
public sealed record Granularity0XArchiveLighterL3OrderBookApi : OpenStringEnum<Granularity0XArchiveLighterL3OrderBookApi>
{
    private Granularity0XArchiveLighterL3OrderBookApi(string value) : base(value)
    {
    }

    public static readonly Granularity0XArchiveLighterL3OrderBookApi Checkpoint = new("checkpoint");

    public static readonly Granularity0XArchiveLighterL3OrderBookApi _30S = new("30s");

    public static readonly Granularity0XArchiveLighterL3OrderBookApi _10S = new("10s");

    public static readonly Granularity0XArchiveLighterL3OrderBookApi _1S = new("1s");

    public static readonly Granularity0XArchiveLighterL3OrderBookApi Tick = new("tick");

    public TResult Match<TResult>(Func<TResult> onCheckpoint,
        Func<TResult> on_30S,
        Func<TResult> on_10S,
        Func<TResult> on_1S,
        Func<TResult> onTick,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Checkpoint => onCheckpoint(),
            _ when this == _30S => on_30S(),
            _ when this == _10S => on_10S(),
            _ when this == _1S => on_1S(),
            _ when this == Tick => onTick(),
            _ => otherwise(Value)
        };

    public void Match(Action onCheckpoint,
        Action on_30S,
        Action on_10S,
        Action on_1S,
        Action onTick,
        Action<string> otherwise)
    {
        if (this == Checkpoint) onCheckpoint();
        else if (this == _30S) on_30S();
        else if (this == _10S) on_10S();
        else if (this == _1S) on_1S();
        else if (this == Tick) onTick();
        else otherwise(Value);
    }
}
