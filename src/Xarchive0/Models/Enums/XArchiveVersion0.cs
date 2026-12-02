using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XArchiveVersion0>))]
public sealed record XArchiveVersion0 : OpenStringEnum<XArchiveVersion0>
{
    private XArchiveVersion0(string value) : base(value)
    {
    }

    public static readonly XArchiveVersion0 _20261001 = new("2026-10-01");

    public TResult Match<TResult>(Func<TResult> on_20261001, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _20261001 => on_20261001(),
            _ => otherwise(Value)
        };

    public void Match(Action on_20261001, Action<string> otherwise)
    {
        if (this == _20261001) on_20261001();
        else otherwise(Value);
    }
}
