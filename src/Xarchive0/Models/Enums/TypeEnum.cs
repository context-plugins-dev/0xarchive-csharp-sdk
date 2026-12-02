using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Value type the parameter accepts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Integer = new("integer");

    public static readonly TypeEnum Number = new("number");

    public static readonly TypeEnum String = new("string");

    public static readonly TypeEnum ArrayOfNumber = new("array_of_number");

    public TResult Match<TResult>(Func<TResult> onInteger,
        Func<TResult> onNumber,
        Func<TResult> onString,
        Func<TResult> onArrayOfNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Integer => onInteger(),
            _ when this == Number => onNumber(),
            _ when this == String => onString(),
            _ when this == ArrayOfNumber => onArrayOfNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onInteger,
        Action onNumber,
        Action onString,
        Action onArrayOfNumber,
        Action<string> otherwise)
    {
        if (this == Integer) onInteger();
        else if (this == Number) onNumber();
        else if (this == String) onString();
        else if (this == ArrayOfNumber) onArrayOfNumber();
        else otherwise(Value);
    }
}
