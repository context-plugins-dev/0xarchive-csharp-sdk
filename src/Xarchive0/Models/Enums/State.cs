using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>pending</c> is queued or waiting to retry, <c>delivered</c> landed, <c>failed</c> is the last attempt's result, and <c>exhausted</c> means the retry window closed without success.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed record State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Pending = new("pending");

    public static readonly State Delivered = new("delivered");

    public static readonly State Failed = new("failed");

    public static readonly State Exhausted = new("exhausted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onDelivered,
        Func<TResult> onFailed,
        Func<TResult> onExhausted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Delivered => onDelivered(),
            _ when this == Failed => onFailed(),
            _ when this == Exhausted => onExhausted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onDelivered,
        Action onFailed,
        Action onExhausted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Delivered) onDelivered();
        else if (this == Failed) onFailed();
        else if (this == Exhausted) onExhausted();
        else otherwise(Value);
    }
}
