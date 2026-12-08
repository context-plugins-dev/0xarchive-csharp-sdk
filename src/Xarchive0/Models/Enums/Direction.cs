using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>received</c> or <c>paid</c>, following the sign of <c>funding_amount</c>; <c>none</c> when the payment rounds to zero.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Direction>))]
public sealed class Direction : OpenStringEnum<Direction>
{
    private Direction(string value) : base(value)
    {
    }

    public static readonly Direction Received = new("received");

    public static readonly Direction Paid = new("paid");

    public static readonly Direction None = new("none");

    public TResult Match<TResult>(Func<TResult> onReceived,
        Func<TResult> onPaid,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Received => onReceived(),
            _ when this == Paid => onPaid(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onReceived, Action onPaid, Action onNone, Action<string> otherwise)
    {
        if (this == Received) onReceived();
        else if (this == Paid) onPaid();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
