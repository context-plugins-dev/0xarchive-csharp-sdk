using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Who the event is about. <c>public</c> is market wide, <c>user</c> is your own account and platform activity, and <c>addresses</c> reports only on wallets on your watched list.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed record Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope Public = new("public");

    public static readonly Scope User = new("user");

    public static readonly Scope Addresses = new("addresses");

    public TResult Match<TResult>(Func<TResult> onPublic,
        Func<TResult> onUser,
        Func<TResult> onAddresses,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == User => onUser(),
            _ when this == Addresses => onAddresses(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onUser, Action onAddresses, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == User) onUser();
        else if (this == Addresses) onAddresses();
        else otherwise(Value);
    }
}
