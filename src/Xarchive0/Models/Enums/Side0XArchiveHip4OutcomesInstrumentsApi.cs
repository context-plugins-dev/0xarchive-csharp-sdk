using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Side index: 0 = Yes, 1 = No
/// </summary>
[JsonConverter(typeof(IntEnumConverter<Side0XArchiveHip4OutcomesInstrumentsApi>))]
public sealed record Side0XArchiveHip4OutcomesInstrumentsApi : OpenIntEnum<Side0XArchiveHip4OutcomesInstrumentsApi>
{
    private Side0XArchiveHip4OutcomesInstrumentsApi(long value) : base(value)
    {
    }

    public static readonly Side0XArchiveHip4OutcomesInstrumentsApi Value0 = new(0L);

    public static readonly Side0XArchiveHip4OutcomesInstrumentsApi Value1 = new(1L);

    public TResult Match<TResult>(Func<TResult> onValue0, Func<TResult> onValue1, Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value0 => onValue0(),
            _ when this == Value1 => onValue1(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue0, Action onValue1, Action<long> otherwise)
    {
        if (this == Value0) onValue0();
        else if (this == Value1) onValue1();
        else otherwise(Value);
    }
}
