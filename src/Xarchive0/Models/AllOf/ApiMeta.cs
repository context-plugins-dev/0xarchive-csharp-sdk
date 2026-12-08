using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models.AllOf;

/// <summary>
/// All Of ResponseMeta, ApiMeta.
/// </summary>
[JsonConverter(typeof(ApiMetaConverter))]
public record ApiMeta
{
    public required ResponseMeta ResponseMeta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required ApiMetaProperties ApiMetaProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public void Deconstruct(out ResponseMeta responseMeta, out ApiMetaProperties apiMetaProperties)
    {
        responseMeta = ResponseMeta;
        apiMetaProperties = ApiMetaProperties;
    }

    public static implicit operator ResponseMeta(ApiMeta value) => value.ResponseMeta;

    public static implicit operator ApiMetaProperties(ApiMeta value) => value.ApiMetaProperties;
}

file class ApiMetaConverter : JsonConverter<ApiMeta>
{
    public override ApiMeta Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var responseMeta = root.Deserialize<ResponseMeta>(options) ??
            throw new JsonException("Failed to deserialize ResponseMeta");
        var apiMetaProperties = root.Deserialize<ApiMetaProperties>(options) ??
            throw new JsonException("Failed to deserialize ApiMetaProperties");
        var extras =
            AdditionalProperties.SharedBy(responseMeta.AdditionalProperties, apiMetaProperties.AdditionalProperties);
        responseMeta.AdditionalProperties.Clear();
        apiMetaProperties.AdditionalProperties.Clear();
        return new ApiMeta
        {
            ResponseMeta = responseMeta,
            ApiMetaProperties = apiMetaProperties,
            AdditionalProperties = extras,
        };
    }

    public override void Write(Utf8JsonWriter writer, ApiMeta value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.ApiMetaProperties, options), written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.ResponseMeta, options), written);
        writer.WriteUnwritten(value.AdditionalProperties, written);
        writer.WriteEndObject();
    }
}
