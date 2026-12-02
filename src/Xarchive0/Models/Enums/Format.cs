using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed record Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Json = new("json");

    public static readonly Format Arrow = new("arrow");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onArrow, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Arrow => onArrow(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onArrow, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Arrow) onArrow();
        else otherwise(Value);
    }
}
