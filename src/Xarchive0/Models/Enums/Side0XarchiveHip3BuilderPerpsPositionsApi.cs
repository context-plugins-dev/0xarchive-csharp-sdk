using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Side0XarchiveHip3BuilderPerpsPositionsApi>))]
public sealed class Side0XarchiveHip3BuilderPerpsPositionsApi : OpenStringEnum<Side0XarchiveHip3BuilderPerpsPositionsApi>
{
    private Side0XarchiveHip3BuilderPerpsPositionsApi(string value) : base(value)
    {
    }

    public static readonly Side0XarchiveHip3BuilderPerpsPositionsApi Long = new("long");

    public static readonly Side0XarchiveHip3BuilderPerpsPositionsApi Short = new("short");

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
