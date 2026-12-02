using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// How deliveries are rendered. <c>json</c>: the signed JSON envelope (<c>WebhookDeliveryEnvelope</c>). <c>discord</c> and <c>slack</c>: a chat message in that service's webhook format, still signed. <c>telegram</c>: a message posted to a connected Telegram chat; Telegram endpoints are created by connecting a chat, not by URL, and their deliveries carry no signature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format0XArchiveWebhooksEndpointsApi>))]
public sealed record Format0XArchiveWebhooksEndpointsApi : OpenStringEnum<Format0XArchiveWebhooksEndpointsApi>
{
    private Format0XArchiveWebhooksEndpointsApi(string value) : base(value)
    {
    }

    public static readonly Format0XArchiveWebhooksEndpointsApi Json = new("json");

    public static readonly Format0XArchiveWebhooksEndpointsApi Discord = new("discord");

    public static readonly Format0XArchiveWebhooksEndpointsApi Slack = new("slack");

    public static readonly Format0XArchiveWebhooksEndpointsApi Telegram = new("telegram");

    public TResult Match<TResult>(Func<TResult> onJson,
        Func<TResult> onDiscord,
        Func<TResult> onSlack,
        Func<TResult> onTelegram,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Discord => onDiscord(),
            _ when this == Slack => onSlack(),
            _ when this == Telegram => onTelegram(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onDiscord, Action onSlack, Action onTelegram, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Discord) onDiscord();
        else if (this == Slack) onSlack();
        else if (this == Telegram) onTelegram();
        else otherwise(Value);
    }
}
