using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// How deliveries are rendered. <c>json</c>: the signed JSON envelope (<c>WebhookDeliveryEnvelope</c>). <c>discord</c> and <c>slack</c>: a chat message in that service's webhook format, still signed. <c>telegram</c>: a message posted to a connected Telegram chat; Telegram endpoints are created by connecting a chat, not by URL, and their deliveries carry no signature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatTelegram>))]
public sealed class FormatTelegram : OpenStringEnum<FormatTelegram>
{
    private FormatTelegram(string value) : base(value)
    {
    }

    public static readonly FormatTelegram Json = new("json");

    public static readonly FormatTelegram Discord = new("discord");

    public static readonly FormatTelegram Slack = new("slack");

    public static readonly FormatTelegram Telegram = new("telegram");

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
