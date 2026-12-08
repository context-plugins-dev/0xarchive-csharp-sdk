using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(IntEnumConverter<NVariantBhuskm>))]
public sealed class NVariantBhuskm : OpenIntEnum<NVariantBhuskm>
{
    private NVariantBhuskm(long value) : base(value)
    {
    }

    public static readonly NVariantBhuskm Value5 = new(5L);

    public static readonly NVariantBhuskm Value20 = new(20L);

    public static readonly NVariantBhuskm Value50 = new(50L);

    public static readonly NVariantBhuskm Value200 = new(200L);

    public TResult Match<TResult>(Func<TResult> onValue5,
        Func<TResult> onValue20,
        Func<TResult> onValue50,
        Func<TResult> onValue200,
        Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value5 => onValue5(),
            _ when this == Value20 => onValue20(),
            _ when this == Value50 => onValue50(),
            _ when this == Value200 => onValue200(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue5, Action onValue20, Action onValue50, Action onValue200, Action<long> otherwise)
    {
        if (this == Value5) onValue5();
        else if (this == Value20) onValue20();
        else if (this == Value50) onValue50();
        else if (this == Value200) onValue200();
        else otherwise(Value);
    }
}
