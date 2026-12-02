using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Market status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XArchiveLighterInstrumentsApi>))]
public sealed record Status0XArchiveLighterInstrumentsApi : OpenStringEnum<Status0XArchiveLighterInstrumentsApi>
{
    private Status0XArchiveLighterInstrumentsApi(string value) : base(value)
    {
    }

    public static readonly Status0XArchiveLighterInstrumentsApi Active = new("active");

    public static readonly Status0XArchiveLighterInstrumentsApi Inactive = new("inactive");

    public static readonly Status0XArchiveLighterInstrumentsApi Delisted = new("delisted");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onDelisted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Delisted => onDelisted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onDelisted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Delisted) onDelisted();
        else otherwise(Value);
    }
}
