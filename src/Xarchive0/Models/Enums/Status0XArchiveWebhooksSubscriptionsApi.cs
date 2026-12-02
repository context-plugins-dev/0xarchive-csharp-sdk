using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>active</c> is serving. <c>auto_paused</c> means delivery was paused for you and nothing is being sent; it stays paused until you resume it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XArchiveWebhooksSubscriptionsApi>))]
public sealed record Status0XArchiveWebhooksSubscriptionsApi : OpenStringEnum<Status0XArchiveWebhooksSubscriptionsApi>
{
    private Status0XArchiveWebhooksSubscriptionsApi(string value) : base(value)
    {
    }

    public static readonly Status0XArchiveWebhooksSubscriptionsApi Active = new("active");

    public static readonly Status0XArchiveWebhooksSubscriptionsApi AutoPaused = new("auto_paused");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onAutoPaused,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == AutoPaused => onAutoPaused(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onAutoPaused, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == AutoPaused) onAutoPaused();
        else otherwise(Value);
    }
}
