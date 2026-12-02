using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Book side.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side0XArchiveLighterL3OrderBookApi>))]
public sealed record Side0XArchiveLighterL3OrderBookApi : OpenStringEnum<Side0XArchiveLighterL3OrderBookApi>
{
    private Side0XArchiveLighterL3OrderBookApi(string value) : base(value)
    {
    }

    public static readonly Side0XArchiveLighterL3OrderBookApi Bid = new("bid");

    public static readonly Side0XArchiveLighterL3OrderBookApi Ask = new("ask");

    public TResult Match<TResult>(Func<TResult> onBid, Func<TResult> onAsk, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bid => onBid(),
            _ when this == Ask => onAsk(),
            _ => otherwise(Value)
        };

    public void Match(Action onBid, Action onAsk, Action<string> otherwise)
    {
        if (this == Bid) onBid();
        else if (this == Ask) onAsk();
        else otherwise(Value);
    }
}
