using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1SymbolsResponseConverter))]
public record V1SymbolsResponse
{
    private readonly Optional<SymbolsResponse> _symbolsResponseValue;

    private readonly Optional<SymbolsEnvelope> _symbolsEnvelopeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1SymbolsResponse(Optional<SymbolsResponse> symbolsResponseValue,
        Optional<SymbolsEnvelope> symbolsEnvelopeValue,
        Optional<UnknownArm> unknownValue)
    {
        _symbolsResponseValue = symbolsResponseValue;
        _symbolsEnvelopeValue = symbolsEnvelopeValue;
        _unknownValue = unknownValue;
    }

    public static V1SymbolsResponse SymbolsResponse(SymbolsResponse value) =>
        new(Optional<SymbolsResponse>.Some(value), default, default);

    public static V1SymbolsResponse SymbolsEnvelope(SymbolsEnvelope value) =>
        new(default, Optional<SymbolsEnvelope>.Some(value), default);

    internal static V1SymbolsResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSymbolsResponse([NotNullWhen(true)] out SymbolsResponse? value) =>
        _symbolsResponseValue.TryGetValue(out value);

    public bool TryGetSymbolsEnvelope([NotNullWhen(true)] out SymbolsEnvelope? value) =>
        _symbolsEnvelopeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1SymbolsResponse(SymbolsResponse value) => SymbolsResponse(value);

    public static implicit operator V1SymbolsResponse(SymbolsEnvelope value) => SymbolsEnvelope(value);

    public TResult Match<TResult>(Func<SymbolsResponse, TResult> onSymbolsResponse,
        Func<SymbolsEnvelope, TResult> onSymbolsEnvelope,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSymbolsResponse(out var symbolsResponseValue) => onSymbolsResponse(symbolsResponseValue),
            _ when TryGetSymbolsEnvelope(out var symbolsEnvelopeValue) => onSymbolsEnvelope(symbolsEnvelopeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1SymbolsResponse)} holds no value.")
        };

    public void Match(Action<SymbolsResponse> onSymbolsResponse,
        Action<SymbolsEnvelope> onSymbolsEnvelope,
        Action<JsonElement> otherwise)
    {
        if (TryGetSymbolsResponse(out var symbolsResponseValue)) onSymbolsResponse(symbolsResponseValue);
        else if (TryGetSymbolsEnvelope(out var symbolsEnvelopeValue)) onSymbolsEnvelope(symbolsEnvelopeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1SymbolsResponse)} holds no value.");
    }

    public virtual bool Equals(V1SymbolsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetSymbolsResponse(out var value) => other.TryGetSymbolsResponse(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSymbolsEnvelope(out var value) => other.TryGetSymbolsEnvelope(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetSymbolsResponse(out var symbolsResponseValue))
        {
            hash.Add(0);
            hash.AddValue(symbolsResponseValue);
        }
        else if (TryGetSymbolsEnvelope(out var symbolsEnvelopeValue))
        {
            hash.Add(1);
            hash.AddValue(symbolsEnvelopeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1SymbolsResponseConverter : JsonConverter<V1SymbolsResponse>
{
    public override V1SymbolsResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SymbolsResponse>(root, options, out var symbolsResponseValue))
        {
            return V1SymbolsResponse.SymbolsResponse(symbolsResponseValue);
        }
        if (JsonSerializer.TryDeserialize<SymbolsEnvelope>(root, options, out var symbolsEnvelopeValue))
        {
            return V1SymbolsResponse.SymbolsEnvelope(symbolsEnvelopeValue);
        }
        return V1SymbolsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V1SymbolsResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetSymbolsResponse(out var symbolsResponseValue))
        {
            JsonSerializer.Serialize(writer, symbolsResponseValue, options);
        }
        else if (value.TryGetSymbolsEnvelope(out var symbolsEnvelopeValue))
        {
            JsonSerializer.Serialize(writer, symbolsEnvelopeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1SymbolsResponse)} contains no valid value to serialize.");
        }
    }
}
