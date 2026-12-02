using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status0XArchiveHip3BuilderPerpsOrdersApi>))]
public sealed record Status0XArchiveHip3BuilderPerpsOrdersApi : OpenStringEnum<Status0XArchiveHip3BuilderPerpsOrdersApi>
{
    private Status0XArchiveHip3BuilderPerpsOrdersApi(string value) : base(value)
    {
    }

    public static readonly Status0XArchiveHip3BuilderPerpsOrdersApi Open = new("open");

    public static readonly Status0XArchiveHip3BuilderPerpsOrdersApi Filled = new("filled");

    public static readonly Status0XArchiveHip3BuilderPerpsOrdersApi Canceled = new("canceled");

    public static readonly Status0XArchiveHip3BuilderPerpsOrdersApi Triggered = new("triggered");

    public static readonly Status0XArchiveHip3BuilderPerpsOrdersApi ForceCanceled = new("force_canceled");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onFilled,
        Func<TResult> onCanceled,
        Func<TResult> onTriggered,
        Func<TResult> onForceCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Filled => onFilled(),
            _ when this == Canceled => onCanceled(),
            _ when this == Triggered => onTriggered(),
            _ when this == ForceCanceled => onForceCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen,
        Action onFilled,
        Action onCanceled,
        Action onTriggered,
        Action onForceCanceled,
        Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Filled) onFilled();
        else if (this == Canceled) onCanceled();
        else if (this == Triggered) onTriggered();
        else if (this == ForceCanceled) onForceCanceled();
        else otherwise(Value);
    }
}
