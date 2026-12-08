using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// How the rows were produced: <c>snapshot</c> (live or hourly snapshot), <c>reconstructed</c> (as-of state between snapshots), or <c>changes</c> (change log), or <c>funding</c> (wallet funding payments).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Snapshot = new("snapshot");

    public static readonly Source Reconstructed = new("reconstructed");

    public static readonly Source Changes = new("changes");

    public static readonly Source Funding = new("funding");

    public TResult Match<TResult>(Func<TResult> onSnapshot,
        Func<TResult> onReconstructed,
        Func<TResult> onChanges,
        Func<TResult> onFunding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Snapshot => onSnapshot(),
            _ when this == Reconstructed => onReconstructed(),
            _ when this == Changes => onChanges(),
            _ when this == Funding => onFunding(),
            _ => otherwise(Value)
        };

    public void Match(Action onSnapshot,
        Action onReconstructed,
        Action onChanges,
        Action onFunding,
        Action<string> otherwise)
    {
        if (this == Snapshot) onSnapshot();
        else if (this == Reconstructed) onReconstructed();
        else if (this == Changes) onChanges();
        else if (this == Funding) onFunding();
        else otherwise(Value);
    }
}
