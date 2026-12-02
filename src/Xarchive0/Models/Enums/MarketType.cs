using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Type of market
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketType>))]
public sealed record MarketType : OpenStringEnum<MarketType>
{
    private MarketType(string value) : base(value)
    {
    }

    public static readonly MarketType Perp = new("perp");

    public static readonly MarketType Spot = new("spot");

    public TResult Match<TResult>(Func<TResult> onPerp, Func<TResult> onSpot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Perp => onPerp(),
            _ when this == Spot => onSpot(),
            _ => otherwise(Value)
        };

    public void Match(Action onPerp, Action onSpot, Action<string> otherwise)
    {
        if (this == Perp) onPerp();
        else if (this == Spot) onSpot();
        else otherwise(Value);
    }
}
