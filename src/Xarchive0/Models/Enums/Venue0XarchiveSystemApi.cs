using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Venue, as <c>meta.venue</c> names it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Venue0XarchiveSystemApi>))]
public sealed class Venue0XarchiveSystemApi : OpenStringEnum<Venue0XarchiveSystemApi>
{
    private Venue0XarchiveSystemApi(string value) : base(value)
    {
    }

    public static readonly Venue0XarchiveSystemApi Hyperliquid = new("hyperliquid");

    public static readonly Venue0XarchiveSystemApi Hip3 = new("hip3");

    public static readonly Venue0XarchiveSystemApi Hip4 = new("hip4");

    public static readonly Venue0XarchiveSystemApi Spot = new("spot");

    public static readonly Venue0XarchiveSystemApi Lighter = new("lighter");

    public static readonly Venue0XarchiveSystemApi RhLighter = new("rh-lighter");

    public TResult Match<TResult>(Func<TResult> onHyperliquid,
        Func<TResult> onHip3,
        Func<TResult> onHip4,
        Func<TResult> onSpot,
        Func<TResult> onLighter,
        Func<TResult> onRhLighter,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hyperliquid => onHyperliquid(),
            _ when this == Hip3 => onHip3(),
            _ when this == Hip4 => onHip4(),
            _ when this == Spot => onSpot(),
            _ when this == Lighter => onLighter(),
            _ when this == RhLighter => onRhLighter(),
            _ => otherwise(Value)
        };

    public void Match(Action onHyperliquid,
        Action onHip3,
        Action onHip4,
        Action onSpot,
        Action onLighter,
        Action onRhLighter,
        Action<string> otherwise)
    {
        if (this == Hyperliquid) onHyperliquid();
        else if (this == Hip3) onHip3();
        else if (this == Hip4) onHip4();
        else if (this == Spot) onSpot();
        else if (this == Lighter) onLighter();
        else if (this == RhLighter) onRhLighter();
        else otherwise(Value);
    }
}
