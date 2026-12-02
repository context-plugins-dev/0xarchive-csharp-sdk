using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Present only when <c>positions</c> is empty: <c>flat</c> (activity is recorded but no position is open), <c>never_seen</c> (no recorded activity in the covered history, with <c>meta.notice</c> and <c>meta.coverage_from</c>), or <c>outside_coverage</c> (the requested instant is before coverage).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountSeen>))]
public sealed record AccountSeen : OpenStringEnum<AccountSeen>
{
    private AccountSeen(string value) : base(value)
    {
    }

    public static readonly AccountSeen Flat = new("flat");

    public static readonly AccountSeen NeverSeen = new("never_seen");

    public static readonly AccountSeen OutsideCoverage = new("outside_coverage");

    public TResult Match<TResult>(Func<TResult> onFlat,
        Func<TResult> onNeverSeen,
        Func<TResult> onOutsideCoverage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Flat => onFlat(),
            _ when this == NeverSeen => onNeverSeen(),
            _ when this == OutsideCoverage => onOutsideCoverage(),
            _ => otherwise(Value)
        };

    public void Match(Action onFlat, Action onNeverSeen, Action onOutsideCoverage, Action<string> otherwise)
    {
        if (this == Flat) onFlat();
        else if (this == NeverSeen) onNeverSeen();
        else if (this == OutsideCoverage) onOutsideCoverage();
        else otherwise(Value);
    }
}
