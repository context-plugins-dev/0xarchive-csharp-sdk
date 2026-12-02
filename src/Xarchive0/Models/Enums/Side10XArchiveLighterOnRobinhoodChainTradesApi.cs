using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Side10XArchiveLighterOnRobinhoodChainTradesApi>))]
public sealed record Side10XArchiveLighterOnRobinhoodChainTradesApi : OpenStringEnum<Side10XArchiveLighterOnRobinhoodChainTradesApi>
{
    private Side10XArchiveLighterOnRobinhoodChainTradesApi(string value) : base(value)
    {
    }

    public static readonly Side10XArchiveLighterOnRobinhoodChainTradesApi Buy = new("buy");

    public static readonly Side10XArchiveLighterOnRobinhoodChainTradesApi Sell = new("sell");

    public TResult Match<TResult>(Func<TResult> onBuy, Func<TResult> onSell, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Buy => onBuy(),
            _ when this == Sell => onSell(),
            _ => otherwise(Value)
        };

    public void Match(Action onBuy, Action onSell, Action<string> otherwise)
    {
        if (this == Buy) onBuy();
        else if (this == Sell) onSell();
        else otherwise(Value);
    }
}
