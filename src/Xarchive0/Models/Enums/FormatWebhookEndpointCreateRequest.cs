using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Delivery format. Omit it to detect from the URL: a Discord webhook URL becomes <c>discord</c>, a Slack incoming-webhook URL becomes <c>slack</c>, anything else <c>json</c>. Case-insensitive. Telegram endpoints are created by connecting a chat, not here.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatWebhookEndpointCreateRequest>))]
public sealed class FormatWebhookEndpointCreateRequest : OpenStringEnum<FormatWebhookEndpointCreateRequest>
{
    private FormatWebhookEndpointCreateRequest(string value) : base(value)
    {
    }

    public static readonly FormatWebhookEndpointCreateRequest Json = new("json");

    public static readonly FormatWebhookEndpointCreateRequest Discord = new("discord");

    public static readonly FormatWebhookEndpointCreateRequest Slack = new("slack");

    public TResult Match<TResult>(Func<TResult> onJson,
        Func<TResult> onDiscord,
        Func<TResult> onSlack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Discord => onDiscord(),
            _ when this == Slack => onSlack(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onDiscord, Action onSlack, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Discord) onDiscord();
        else if (this == Slack) onSlack();
        else otherwise(Value);
    }
}
