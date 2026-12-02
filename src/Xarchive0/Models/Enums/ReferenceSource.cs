using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Price source used for the bounds.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReferenceSource>))]
public sealed record ReferenceSource : OpenStringEnum<ReferenceSource>
{
    private ReferenceSource(string value) : base(value)
    {
    }

    public static readonly ReferenceSource External = new("external");

    public static readonly ReferenceSource Mark = new("mark");

    public TResult Match<TResult>(Func<TResult> onExternal, Func<TResult> onMark, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == External => onExternal(),
            _ when this == Mark => onMark(),
            _ => otherwise(Value)
        };

    public void Match(Action onExternal, Action onMark, Action<string> otherwise)
    {
        if (this == External) onExternal();
        else if (this == Mark) onMark();
        else otherwise(Value);
    }
}
