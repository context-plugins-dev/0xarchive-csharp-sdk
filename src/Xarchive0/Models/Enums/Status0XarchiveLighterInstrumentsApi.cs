using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Market status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XarchiveLighterInstrumentsApi>))]
public sealed class Status0XarchiveLighterInstrumentsApi : OpenStringEnum<Status0XarchiveLighterInstrumentsApi>
{
    private Status0XarchiveLighterInstrumentsApi(string value) : base(value)
    {
    }

    public static readonly Status0XarchiveLighterInstrumentsApi Active = new("active");

    public static readonly Status0XarchiveLighterInstrumentsApi Inactive = new("inactive");

    public static readonly Status0XarchiveLighterInstrumentsApi Delisted = new("delisted");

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
