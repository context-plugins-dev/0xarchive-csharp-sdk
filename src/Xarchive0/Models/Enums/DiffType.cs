using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// new = order joined the book, update = resting size changed, remove = filled or canceled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DiffType>))]
public sealed record DiffType : OpenStringEnum<DiffType>
{
    private DiffType(string value) : base(value)
    {
    }

    public static readonly DiffType New = new("new");

    public static readonly DiffType Update = new("update");

    public static readonly DiffType Remove = new("remove");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onUpdate,
        Func<TResult> onRemove,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Update => onUpdate(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onUpdate, Action onRemove, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Update) onUpdate();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
