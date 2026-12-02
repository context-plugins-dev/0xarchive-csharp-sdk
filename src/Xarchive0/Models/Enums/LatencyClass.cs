using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Rough delivery latency for the type, measured from the occurrence to the first delivery attempt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LatencyClass>))]
public sealed record LatencyClass : OpenStringEnum<LatencyClass>
{
    private LatencyClass(string value) : base(value)
    {
    }

    public static readonly LatencyClass Seconds = new("seconds");

    public static readonly LatencyClass Minutes = new("minutes");

    public TResult Match<TResult>(Func<TResult> onSeconds, Func<TResult> onMinutes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Seconds => onSeconds(),
            _ when this == Minutes => onMinutes(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeconds, Action onMinutes, Action<string> otherwise)
    {
        if (this == Seconds) onSeconds();
        else if (this == Minutes) onMinutes();
        else otherwise(Value);
    }
}
