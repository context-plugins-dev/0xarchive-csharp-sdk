using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Snapshot storage form used to answer the request. raw means query-time bins over stored fine-grained levels; histogram means proportional re-binning of a retained base histogram.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source0XArchiveHip3LiquidationsApi>))]
public sealed record Source0XArchiveHip3LiquidationsApi : OpenStringEnum<Source0XArchiveHip3LiquidationsApi>
{
    private Source0XArchiveHip3LiquidationsApi(string value) : base(value)
    {
    }

    public static readonly Source0XArchiveHip3LiquidationsApi Raw = new("raw");

    public static readonly Source0XArchiveHip3LiquidationsApi Histogram = new("histogram");

    public TResult Match<TResult>(Func<TResult> onRaw, Func<TResult> onHistogram, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Raw => onRaw(),
            _ when this == Histogram => onHistogram(),
            _ => otherwise(Value)
        };

    public void Match(Action onRaw, Action onHistogram, Action<string> otherwise)
    {
        if (this == Raw) onRaw();
        else if (this == Histogram) onHistogram();
        else otherwise(Value);
    }
}
