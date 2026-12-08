using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AnyOf;

[JsonConverter(typeof(V1StatusCoverageResponseConverter))]
public record V1StatusCoverageResponse
{
    private readonly Optional<Version202610010XarchiveSystemApi> _version202610010XarchiveSystemApiValue;

    private readonly Optional<DefaultShapeGetDataQualityCoverage> _defaultShapeGetDataQualityCoverageValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1StatusCoverageResponse(Optional<Version202610010XarchiveSystemApi> version202610010XarchiveSystemApiValue,
        Optional<DefaultShapeGetDataQualityCoverage> defaultShapeGetDataQualityCoverageValue,
        Optional<UnknownArm> unknownValue)
    {
        _version202610010XarchiveSystemApiValue = version202610010XarchiveSystemApiValue;
        _defaultShapeGetDataQualityCoverageValue = defaultShapeGetDataQualityCoverageValue;
        _unknownValue = unknownValue;
    }

    public static V1StatusCoverageResponse Version202610010XarchiveSystemApi(Version202610010XarchiveSystemApi value) =>
        new(Optional<Version202610010XarchiveSystemApi>.Some(value), default, default);

    public static V1StatusCoverageResponse DefaultShapeGetDataQualityCoverage(DefaultShapeGetDataQualityCoverage value) =>
        new(default, Optional<DefaultShapeGetDataQualityCoverage>.Some(value), default);

    internal static V1StatusCoverageResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVersion202610010XarchiveSystemApi([NotNullWhen(true)] out Version202610010XarchiveSystemApi? value) =>
        _version202610010XarchiveSystemApiValue.TryGetValue(out value);

    public bool TryGetDefaultShapeGetDataQualityCoverage([NotNullWhen(true)] out DefaultShapeGetDataQualityCoverage? value) =>
        _defaultShapeGetDataQualityCoverageValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1StatusCoverageResponse(Version202610010XarchiveSystemApi value) =>
        Version202610010XarchiveSystemApi(value);

    public static implicit operator V1StatusCoverageResponse(DefaultShapeGetDataQualityCoverage value) =>
        DefaultShapeGetDataQualityCoverage(value);

    public TResult Match<TResult>(Func<Version202610010XarchiveSystemApi, TResult> onVersion202610010XarchiveSystemApi,
        Func<DefaultShapeGetDataQualityCoverage, TResult> onDefaultShapeGetDataQualityCoverage,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVersion202610010XarchiveSystemApi(
                out var version202610010XarchiveSystemApiValue) => onVersion202610010XarchiveSystemApi(
                version202610010XarchiveSystemApiValue),
            _ when TryGetDefaultShapeGetDataQualityCoverage(
                out var defaultShapeGetDataQualityCoverageValue) => onDefaultShapeGetDataQualityCoverage(
                defaultShapeGetDataQualityCoverageValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1StatusCoverageResponse)} holds no value.")
        };

    public void Match(Action<Version202610010XarchiveSystemApi> onVersion202610010XarchiveSystemApi,
        Action<DefaultShapeGetDataQualityCoverage> onDefaultShapeGetDataQualityCoverage,
        Action<JsonElement> otherwise)
    {
        if (TryGetVersion202610010XarchiveSystemApi(
            out var version202610010XarchiveSystemApiValue)) onVersion202610010XarchiveSystemApi(
            version202610010XarchiveSystemApiValue);
        else if (TryGetDefaultShapeGetDataQualityCoverage(
            out var defaultShapeGetDataQualityCoverageValue)) onDefaultShapeGetDataQualityCoverage(
            defaultShapeGetDataQualityCoverageValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1StatusCoverageResponse)} holds no value.");
    }

    public virtual bool Equals(V1StatusCoverageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVersion202610010XarchiveSystemApi(
                out var value) => other.TryGetVersion202610010XarchiveSystemApi(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDefaultShapeGetDataQualityCoverage(
                out var value) => other.TryGetDefaultShapeGetDataQualityCoverage(out var otherValue)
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

        if (TryGetVersion202610010XarchiveSystemApi(out var version202610010XarchiveSystemApiValue))
        {
            hash.Add(0);
            hash.AddValue(version202610010XarchiveSystemApiValue);
        }
        else if (TryGetDefaultShapeGetDataQualityCoverage(out var defaultShapeGetDataQualityCoverageValue))
        {
            hash.Add(1);
            hash.AddValue(defaultShapeGetDataQualityCoverageValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1StatusCoverageResponseConverter : JsonConverter<V1StatusCoverageResponse>
{
    public override V1StatusCoverageResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Version202610010XarchiveSystemApi>(
            root,
            options,
            out var version202610010XarchiveSystemApiValue))
        {
            return V1StatusCoverageResponse.Version202610010XarchiveSystemApi(version202610010XarchiveSystemApiValue);
        }
        if (JsonSerializer.TryDeserialize<DefaultShapeGetDataQualityCoverage>(
            root,
            options,
            out var defaultShapeGetDataQualityCoverageValue))
        {
            return V1StatusCoverageResponse.DefaultShapeGetDataQualityCoverage(defaultShapeGetDataQualityCoverageValue);
        }
        return V1StatusCoverageResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V1StatusCoverageResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetVersion202610010XarchiveSystemApi(out var version202610010XarchiveSystemApiValue))
        {
            JsonSerializer.Serialize(writer, version202610010XarchiveSystemApiValue, options);
        }
        else if (value.TryGetDefaultShapeGetDataQualityCoverage(out var defaultShapeGetDataQualityCoverageValue))
        {
            JsonSerializer.Serialize(writer, defaultShapeGetDataQualityCoverageValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1StatusCoverageResponse)} contains no valid value to serialize.");
        }
    }
}
