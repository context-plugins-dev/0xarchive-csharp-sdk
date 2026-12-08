using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SideBid>))]
public sealed class SideBid : OpenStringEnum<SideBid>
{
    private SideBid(string value) : base(value)
    {
    }

    public static readonly SideBid Bid = new("bid");

    public static readonly SideBid Ask = new("ask");

    public static readonly SideBid Buy = new("buy");

    public static readonly SideBid Sell = new("sell");

    public static readonly SideBid B = new("B");

    public static readonly SideBid A = new("A");

    public TResult Match<TResult>(Func<TResult> onBid,
        Func<TResult> onAsk,
        Func<TResult> onBuy,
        Func<TResult> onSell,
        Func<TResult> onB,
        Func<TResult> onA,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bid => onBid(),
            _ when this == Ask => onAsk(),
            _ when this == Buy => onBuy(),
            _ when this == Sell => onSell(),
            _ when this == B => onB(),
            _ when this == A => onA(),
            _ => otherwise(Value)
        };

    public void Match(Action onBid,
        Action onAsk,
        Action onBuy,
        Action onSell,
        Action onB,
        Action onA,
        Action<string> otherwise)
    {
        if (this == Bid) onBid();
        else if (this == Ask) onAsk();
        else if (this == Buy) onBuy();
        else if (this == Sell) onSell();
        else if (this == B) onB();
        else if (this == A) onA();
        else otherwise(Value);
    }
}
