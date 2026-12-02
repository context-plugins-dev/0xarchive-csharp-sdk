using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Subscription tier to purchase
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Tier>))]
public sealed record Tier : OpenStringEnum<Tier>
{
    private Tier(string value) : base(value)
    {
    }

    public static readonly Tier Build = new("build");

    public static readonly Tier Pro = new("pro");

    public TResult Match<TResult>(Func<TResult> onBuild, Func<TResult> onPro, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Build => onBuild(),
            _ when this == Pro => onPro(),
            _ => otherwise(Value)
        };

    public void Match(Action onBuild, Action onPro, Action<string> otherwise)
    {
        if (this == Build) onBuild();
        else if (this == Pro) onPro();
        else otherwise(Value);
    }
}
