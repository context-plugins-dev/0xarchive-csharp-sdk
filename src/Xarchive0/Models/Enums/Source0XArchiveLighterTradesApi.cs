using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Row provenance: 'bucket' = canonical (finalized by the daily Lighter Foundation reconcile), 'ws' = preliminary real-time capture
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source0XArchiveLighterTradesApi>))]
public sealed record Source0XArchiveLighterTradesApi : OpenStringEnum<Source0XArchiveLighterTradesApi>
{
    private Source0XArchiveLighterTradesApi(string value) : base(value)
    {
    }

    public static readonly Source0XArchiveLighterTradesApi Bucket = new("bucket");

    public static readonly Source0XArchiveLighterTradesApi Ws = new("ws");

    public TResult Match<TResult>(Func<TResult> onBucket, Func<TResult> onWs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bucket => onBucket(),
            _ when this == Ws => onWs(),
            _ => otherwise(Value)
        };

    public void Match(Action onBucket, Action onWs, Action<string> otherwise)
    {
        if (this == Bucket) onBucket();
        else if (this == Ws) onWs();
        else otherwise(Value);
    }
}
