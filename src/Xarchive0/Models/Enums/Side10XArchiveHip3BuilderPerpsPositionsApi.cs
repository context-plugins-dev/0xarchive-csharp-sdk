using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Position side.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side10XArchiveHip3BuilderPerpsPositionsApi>))]
public sealed record Side10XArchiveHip3BuilderPerpsPositionsApi : OpenStringEnum<Side10XArchiveHip3BuilderPerpsPositionsApi>
{
    private Side10XArchiveHip3BuilderPerpsPositionsApi(string value) : base(value)
    {
    }

    public static readonly Side10XArchiveHip3BuilderPerpsPositionsApi Long = new("long");

    public static readonly Side10XArchiveHip3BuilderPerpsPositionsApi Short = new("short");

    public TResult Match<TResult>(Func<TResult> onLong, Func<TResult> onShort, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Long => onLong(),
            _ when this == Short => onShort(),
            _ => otherwise(Value)
        };

    public void Match(Action onLong, Action onShort, Action<string> otherwise)
    {
        if (this == Long) onLong();
        else if (this == Short) onShort();
        else otherwise(Value);
    }
}
