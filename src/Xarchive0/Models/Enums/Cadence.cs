using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>event</c>: one row per exchange event. <c>snapshot</c>: periodic state. <c>sample</c>: periodic metric readings. <c>interval</c>: buckets of the <c>interval</c> parameter. <c>reference</c>: catalog data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Cadence>))]
public sealed class Cadence : OpenStringEnum<Cadence>
{
    private Cadence(string value) : base(value)
    {
    }

    public static readonly Cadence Event = new("event");

    public static readonly Cadence Snapshot = new("snapshot");

    public static readonly Cadence Sample = new("sample");

    public static readonly Cadence Interval = new("interval");

    public static readonly Cadence Reference = new("reference");

    public TResult Match<TResult>(Func<TResult> onEvent,
        Func<TResult> onSnapshot,
        Func<TResult> onSample,
        Func<TResult> onInterval,
        Func<TResult> onReference,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Event => onEvent(),
            _ when this == Snapshot => onSnapshot(),
            _ when this == Sample => onSample(),
            _ when this == Interval => onInterval(),
            _ when this == Reference => onReference(),
            _ => otherwise(Value)
        };

    public void Match(Action onEvent,
        Action onSnapshot,
        Action onSample,
        Action onInterval,
        Action onReference,
        Action<string> otherwise)
    {
        if (this == Event) onEvent();
        else if (this == Snapshot) onSnapshot();
        else if (this == Sample) onSample();
        else if (this == Interval) onInterval();
        else if (this == Reference) onReference();
        else otherwise(Value);
    }
}
