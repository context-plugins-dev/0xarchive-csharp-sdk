using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>exact</c> counted every occurrence in the window. <c>sampled</c> scaled the counts from a capped scan, and the note says by how much. <c>replayed</c> re-ran a windowed rule over history at your own parameters.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed record Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Exact = new("exact");

    public static readonly Mode Sampled = new("sampled");

    public static readonly Mode Replayed = new("replayed");

    public TResult Match<TResult>(Func<TResult> onExact,
        Func<TResult> onSampled,
        Func<TResult> onReplayed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Exact => onExact(),
            _ when this == Sampled => onSampled(),
            _ when this == Replayed => onReplayed(),
            _ => otherwise(Value)
        };

    public void Match(Action onExact, Action onSampled, Action onReplayed, Action<string> otherwise)
    {
        if (this == Exact) onExact();
        else if (this == Sampled) onSampled();
        else if (this == Replayed) onReplayed();
        else otherwise(Value);
    }
}
