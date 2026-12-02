using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Trade side: 'B' (buy) or 'A' (sell/ask)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side10XArchiveHyperliquidSpotApi>))]
public sealed record Side10XArchiveHyperliquidSpotApi : OpenStringEnum<Side10XArchiveHyperliquidSpotApi>
{
    private Side10XArchiveHyperliquidSpotApi(string value) : base(value)
    {
    }

    public static readonly Side10XArchiveHyperliquidSpotApi A = new("A");

    public static readonly Side10XArchiveHyperliquidSpotApi B = new("B");

    public TResult Match<TResult>(Func<TResult> onA, Func<TResult> onB, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A => onA(),
            _ when this == B => onB(),
            _ => otherwise(Value)
        };

    public void Match(Action onA, Action onB, Action<string> otherwise)
    {
        if (this == A) onA();
        else if (this == B) onB();
        else otherwise(Value);
    }
}
