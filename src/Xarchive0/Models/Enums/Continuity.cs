using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>ok</c> when <c>start_position</c> continues the previous leg exactly, <c>inferred</c> when it was bridged, <c>first_seen</c> for the first leg recorded for the account and market, <c>quarantined</c> when the chain is broken and the leg is held out of position state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Continuity>))]
public sealed record Continuity : OpenStringEnum<Continuity>
{
    private Continuity(string value) : base(value)
    {
    }

    public static readonly Continuity Ok = new("ok");

    public static readonly Continuity Inferred = new("inferred");

    public static readonly Continuity FirstSeen = new("first_seen");

    public static readonly Continuity Quarantined = new("quarantined");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onInferred,
        Func<TResult> onFirstSeen,
        Func<TResult> onQuarantined,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Inferred => onInferred(),
            _ when this == FirstSeen => onFirstSeen(),
            _ when this == Quarantined => onQuarantined(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk,
        Action onInferred,
        Action onFirstSeen,
        Action onQuarantined,
        Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Inferred) onInferred();
        else if (this == FirstSeen) onFirstSeen();
        else if (this == Quarantined) onQuarantined();
        else otherwise(Value);
    }
}
