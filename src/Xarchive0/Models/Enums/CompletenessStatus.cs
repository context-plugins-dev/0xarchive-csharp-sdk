using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CompletenessStatus>))]
public sealed record CompletenessStatus : OpenStringEnum<CompletenessStatus>
{
    private CompletenessStatus(string value) : base(value)
    {
    }

    public static readonly CompletenessStatus Met = new("met");

    public static readonly CompletenessStatus Missed = new("missed");

    public TResult Match<TResult>(Func<TResult> onMet, Func<TResult> onMissed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Met => onMet(),
            _ when this == Missed => onMissed(),
            _ => otherwise(Value)
        };

    public void Match(Action onMet, Action onMissed, Action<string> otherwise)
    {
        if (this == Met) onMet();
        else if (this == Missed) onMissed();
        else otherwise(Value);
    }
}
