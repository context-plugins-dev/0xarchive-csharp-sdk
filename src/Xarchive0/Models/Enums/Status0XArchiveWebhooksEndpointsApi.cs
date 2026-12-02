using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>active</c> is serving. <c>auto_disabled</c> means a long run of failed deliveries switched it off; bring it back with the enable route, which also resets the failure count. <c>disabled</c> is reserved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status0XArchiveWebhooksEndpointsApi>))]
public sealed record Status0XArchiveWebhooksEndpointsApi : OpenStringEnum<Status0XArchiveWebhooksEndpointsApi>
{
    private Status0XArchiveWebhooksEndpointsApi(string value) : base(value)
    {
    }

    public static readonly Status0XArchiveWebhooksEndpointsApi Active = new("active");

    public static readonly Status0XArchiveWebhooksEndpointsApi Disabled = new("disabled");

    public static readonly Status0XArchiveWebhooksEndpointsApi AutoDisabled = new("auto_disabled");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDisabled,
        Func<TResult> onAutoDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Disabled => onDisabled(),
            _ when this == AutoDisabled => onAutoDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDisabled, Action onAutoDisabled, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Disabled) onDisabled();
        else if (this == AutoDisabled) onAutoDisabled();
        else otherwise(Value);
    }
}
