using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status3>))]
public sealed record Status3 : OpenStringEnum<Status3>
{
    private Status3(string value) : base(value)
    {
    }

    public static readonly Status3 Open = new("open");

    public static readonly Status3 Investigating = new("investigating");

    public static readonly Status3 Identified = new("identified");

    public static readonly Status3 Monitoring = new("monitoring");

    public static readonly Status3 Resolved = new("resolved");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onInvestigating,
        Func<TResult> onIdentified,
        Func<TResult> onMonitoring,
        Func<TResult> onResolved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Investigating => onInvestigating(),
            _ when this == Identified => onIdentified(),
            _ when this == Monitoring => onMonitoring(),
            _ when this == Resolved => onResolved(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen,
        Action onInvestigating,
        Action onIdentified,
        Action onMonitoring,
        Action onResolved,
        Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Investigating) onInvestigating();
        else if (this == Identified) onIdentified();
        else if (this == Monitoring) onMonitoring();
        else if (this == Resolved) onResolved();
        else otherwise(Value);
    }
}
