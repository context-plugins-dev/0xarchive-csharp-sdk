using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Overall system status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status2>))]
public sealed record Status2 : OpenStringEnum<Status2>
{
    private Status2(string value) : base(value)
    {
    }

    public static readonly Status2 Operational = new("operational");

    public static readonly Status2 Degraded = new("degraded");

    public static readonly Status2 Outage = new("outage");

    public static readonly Status2 Maintenance = new("maintenance");

    public TResult Match<TResult>(Func<TResult> onOperational,
        Func<TResult> onDegraded,
        Func<TResult> onOutage,
        Func<TResult> onMaintenance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Operational => onOperational(),
            _ when this == Degraded => onDegraded(),
            _ when this == Outage => onOutage(),
            _ when this == Maintenance => onMaintenance(),
            _ => otherwise(Value)
        };

    public void Match(Action onOperational,
        Action onDegraded,
        Action onOutage,
        Action onMaintenance,
        Action<string> otherwise)
    {
        if (this == Operational) onOperational();
        else if (this == Degraded) onDegraded();
        else if (this == Outage) onOutage();
        else if (this == Maintenance) onMaintenance();
        else otherwise(Value);
    }
}
