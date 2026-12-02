using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Type of instrument
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentType>))]
public sealed record InstrumentType : OpenStringEnum<InstrumentType>
{
    private InstrumentType(string value) : base(value)
    {
    }

    public static readonly InstrumentType Perp = new("perp");

    public static readonly InstrumentType Spot = new("spot");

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
