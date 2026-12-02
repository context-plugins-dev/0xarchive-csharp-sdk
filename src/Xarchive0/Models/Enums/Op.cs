using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Comparison to apply. Symbol spellings such as <c>&gt;=</c> are accepted on the way in and stored in the canonical spelling shown here.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Op>))]
public sealed record Op : OpenStringEnum<Op>
{
    private Op(string value) : base(value)
    {
    }

    public static readonly Op GreaterThan = new("greater_than");

    public static readonly Op GreaterThanOrEqual = new("greater_than_or_equal");

    public static readonly Op LessThan = new("less_than");

    public static readonly Op LessThanOrEqual = new("less_than_or_equal");

    public static readonly Op Equal = new("equal");

    public static readonly Op NotEqual = new("not_equal");

    public static readonly Op Between = new("between");

    public static readonly Op NotBetween = new("not_between");

    public static readonly Op In = new("in");

    public static readonly Op NotIn = new("not_in");

    public static readonly Op Contains = new("contains");

    public static readonly Op NotContains = new("not_contains");

    public static readonly Op StartsWith = new("starts_with");

    public static readonly Op EndsWith = new("ends_with");

    public static readonly Op Before = new("before");

    public static readonly Op After = new("after");

    public static readonly Op IsEmpty = new("is_empty");

    public static readonly Op IsNotEmpty = new("is_not_empty");

    public TResult Match<TResult>(Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanOrEqual,
        Func<TResult> onEqual,
        Func<TResult> onNotEqual,
        Func<TResult> onBetween,
        Func<TResult> onNotBetween,
        Func<TResult> onIn,
        Func<TResult> onNotIn,
        Func<TResult> onContains,
        Func<TResult> onNotContains,
        Func<TResult> onStartsWith,
        Func<TResult> onEndsWith,
        Func<TResult> onBefore,
        Func<TResult> onAfter,
        Func<TResult> onIsEmpty,
        Func<TResult> onIsNotEmpty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ when this == Equal => onEqual(),
            _ when this == NotEqual => onNotEqual(),
            _ when this == Between => onBetween(),
            _ when this == NotBetween => onNotBetween(),
            _ when this == In => onIn(),
            _ when this == NotIn => onNotIn(),
            _ when this == Contains => onContains(),
            _ when this == NotContains => onNotContains(),
            _ when this == StartsWith => onStartsWith(),
            _ when this == EndsWith => onEndsWith(),
            _ when this == Before => onBefore(),
            _ when this == After => onAfter(),
            _ when this == IsEmpty => onIsEmpty(),
            _ when this == IsNotEmpty => onIsNotEmpty(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThan,
        Action onGreaterThanOrEqual,
        Action onLessThan,
        Action onLessThanOrEqual,
        Action onEqual,
        Action onNotEqual,
        Action onBetween,
        Action onNotBetween,
        Action onIn,
        Action onNotIn,
        Action onContains,
        Action onNotContains,
        Action onStartsWith,
        Action onEndsWith,
        Action onBefore,
        Action onAfter,
        Action onIsEmpty,
        Action onIsNotEmpty,
        Action<string> otherwise)
    {
        if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else if (this == Equal) onEqual();
        else if (this == NotEqual) onNotEqual();
        else if (this == Between) onBetween();
        else if (this == NotBetween) onNotBetween();
        else if (this == In) onIn();
        else if (this == NotIn) onNotIn();
        else if (this == Contains) onContains();
        else if (this == NotContains) onNotContains();
        else if (this == StartsWith) onStartsWith();
        else if (this == EndsWith) onEndsWith();
        else if (this == Before) onBefore();
        else if (this == After) onAfter();
        else if (this == IsEmpty) onIsEmpty();
        else if (this == IsNotEmpty) onIsNotEmpty();
        else otherwise(Value);
    }
}
