using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Position side.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SidePosition>))]
public sealed class SidePosition : OpenStringEnum<SidePosition>
{
    private SidePosition(string value) : base(value)
    {
    }

    public static readonly SidePosition Long = new("long");

    public static readonly SidePosition Short = new("short");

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
