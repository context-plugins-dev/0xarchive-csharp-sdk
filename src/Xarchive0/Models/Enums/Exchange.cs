using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Exchange>))]
public sealed record Exchange : OpenStringEnum<Exchange>
{
    private Exchange(string value) : base(value)
    {
    }

    public static readonly Exchange Hyperliquid = new("hyperliquid");

    public static readonly Exchange Lighter = new("lighter");

    public static readonly Exchange Hip3 = new("hip3");

    public static readonly Exchange Spot = new("spot");

    public static readonly Exchange Hip4 = new("hip4");

    public TResult Match<TResult>(Func<TResult> onHyperliquid,
        Func<TResult> onLighter,
        Func<TResult> onHip3,
        Func<TResult> onSpot,
        Func<TResult> onHip4,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hyperliquid => onHyperliquid(),
            _ when this == Lighter => onLighter(),
            _ when this == Hip3 => onHip3(),
            _ when this == Spot => onSpot(),
            _ when this == Hip4 => onHip4(),
            _ => otherwise(Value)
        };

    public void Match(Action onHyperliquid,
        Action onLighter,
        Action onHip3,
        Action onSpot,
        Action onHip4,
        Action<string> otherwise)
    {
        if (this == Hyperliquid) onHyperliquid();
        else if (this == Lighter) onLighter();
        else if (this == Hip3) onHip3();
        else if (this == Spot) onSpot();
        else if (this == Hip4) onHip4();
        else otherwise(Value);
    }
}
