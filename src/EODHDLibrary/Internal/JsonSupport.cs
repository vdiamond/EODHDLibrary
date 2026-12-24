using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EODHDLibrary.Internal;

/// <summary>Shared JSON helpers and converters for EODHD quirks.</summary>
internal static class JsonSupport
{
    public static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
        };
        options.Converters.Add(new FlexibleDateOnlyConverter());
        options.Converters.Add(new FlexibleNullableDateOnlyConverter());
        options.Converters.Add(new FlexibleDateTimeConverter());
        options.Converters.Add(new FlexibleNullableDateTimeConverter());
        options.Converters.Add(new FlexibleTimeOnlyConverter());
        options.Converters.Add(new FlexibleNullableTimeOnlyConverter());
        options.Converters.Add(new NaToNullObjectConverterFactory());
        return options;
    }

    public static bool IsSentinel(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        return value.Equals("NA", StringComparison.OrdinalIgnoreCase)
            || value.Equals("n/a", StringComparison.OrdinalIgnoreCase)
            || value.Equals("0000-00-00", StringComparison.Ordinal);
    }

    public static bool IsNaSection(JsonElement element)
    {
        return element.ValueKind == JsonValueKind.String && IsSentinel(element.GetString());
    }

    public static DateOnly? ReadDateOnly(JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        if (element.ValueKind == JsonValueKind.String)
        {
            return ParseDateOnly(element.GetString());
        }

        return null;
    }

    public static DateOnly ParseDateOnlyRequired(JsonElement element)
    {
        var parsed = ReadDateOnly(element);
        if (parsed is null)
        {
            throw new JsonException("A required date value was missing or invalid.");
        }

        return parsed.Value;
    }

    public static DateOnly? ParseDateOnly(string? value)
    {
        if (IsSentinel(value) || value is null)
        {
            return null;
        }

        if (DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var dateTime))
        {
            return DateOnly.FromDateTime(dateTime);
        }

        if (value.Length >= 10 && DateOnly.TryParse(value[..10], CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            return date;
        }

        throw new JsonException($"The date value '{value}' is invalid.");
    }

    public static DateTime? ReadDateTime(JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        if (element.ValueKind == JsonValueKind.Number && element.TryGetInt64(out var unix))
        {
            return DateTimeOffset.FromUnixTimeSeconds(unix).UtcDateTime;
        }

        if (element.ValueKind == JsonValueKind.String)
        {
            var text = element.GetString();
            if (IsSentinel(text) || text is null)
            {
                return null;
            }

            if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out unix))
            {
                return DateTimeOffset.FromUnixTimeSeconds(unix).UtcDateTime;
            }

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
            {
                return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
            }
        }

        throw new JsonException("The timestamp value is invalid.");
    }

    public static decimal? ReadDecimal(JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        if (element.ValueKind == JsonValueKind.Number && element.TryGetDecimal(out var number))
        {
            return number;
        }

        if (element.ValueKind == JsonValueKind.String)
        {
            var text = element.GetString();
            if (IsSentinel(text) || text is null)
            {
                return null;
            }

            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out number))
            {
                return number;
            }
        }

        throw new JsonException("The numeric value is invalid.");
    }

    public static long? ReadInt64(JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        if (element.ValueKind == JsonValueKind.Number && element.TryGetInt64(out var number))
        {
            return number;
        }

        if (element.ValueKind == JsonValueKind.String)
        {
            var text = element.GetString();
            if (IsSentinel(text) || text is null)
            {
                return null;
            }

            if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
            {
                return number;
            }

            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var dec))
            {
                return (long)dec;
            }
        }

        throw new JsonException("The integer value is invalid.");
    }

    public static string? ReadString(JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        if (element.ValueKind == JsonValueKind.String)
        {
            return element.GetString();
        }

        if (element.ValueKind is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False)
        {
            return element.ToString();
        }

        return element.GetRawText();
    }

    public static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            value = default;
            return false;
        }

        if (element.TryGetProperty(name, out value))
        {
            return true;
        }

        foreach (var property in element.EnumerateObject())
        {
            if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    public static T? DeserializeSection<T>(JsonElement element, JsonSerializerOptions options)
        where T : class
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined || IsNaSection(element))
        {
            return null;
        }

        return element.Deserialize<T>(options);
    }
}

internal sealed class FlexibleDateOnlyConverter : JsonConverter<DateOnly>
{
    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var parsed = JsonSupport.ParseDateOnly(reader.GetString());
            if (parsed is null)
            {
                throw new JsonException("A required date value was missing or invalid.");
            }

            return parsed.Value;
        }

        throw new JsonException("The date value is invalid.");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }
}

internal sealed class FlexibleNullableDateOnlyConverter : JsonConverter<DateOnly?>
{
    public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            return JsonSupport.ParseDateOnly(reader.GetString());
        }

        throw new JsonException("The date value is invalid.");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }
}

internal sealed class FlexibleDateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var parsed = JsonSupport.ReadDateTime(doc.RootElement);
        if (parsed is null)
        {
            throw new JsonException("A required timestamp value was missing or invalid.");
        }

        return parsed.Value;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture));
    }
}

internal sealed class FlexibleNullableDateTimeConverter : JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        using var doc = JsonDocument.ParseValue(ref reader);
        return JsonSupport.ReadDateTime(doc.RootElement);
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture));
    }
}

internal sealed class FlexibleTimeOnlyConverter : JsonConverter<TimeOnly>
{
    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String && TimeOnly.TryParse(reader.GetString(), CultureInfo.InvariantCulture, out var time))
        {
            return time;
        }

        throw new JsonException("The time value is invalid.");
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
    }
}

internal sealed class FlexibleNullableTimeOnlyConverter : JsonConverter<TimeOnly?>
{
    public override TimeOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var text = reader.GetString();
            if (JsonSupport.IsSentinel(text) || text is null)
            {
                return null;
            }

            if (TimeOnly.TryParse(text, CultureInfo.InvariantCulture, out var time))
            {
                return time;
            }
        }

        throw new JsonException("The time value is invalid.");
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
    }
}

internal sealed class NaToNullObjectConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert.IsClass && typeToConvert != typeof(string) && !typeof(System.Collections.IEnumerable).IsAssignableFrom(typeToConvert);
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(NaToNullObjectConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }
}

internal sealed class NaToNullObjectConverter<T> : JsonConverter<T>
    where T : class
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            if (JsonSupport.IsSentinel(reader.GetString()))
            {
                return null;
            }

            throw new JsonException($"Unexpected string value for {typeof(T).Name}.");
        }

        using var doc = JsonDocument.ParseValue(ref reader);
        return doc.RootElement.Deserialize<T>(CreateInnerOptions(options));
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, CreateInnerOptions(options));
    }

    #region private
    private static JsonSerializerOptions CreateInnerOptions(JsonSerializerOptions options)
    {
        var inner = new JsonSerializerOptions(options);
        for (var i = inner.Converters.Count - 1; i >= 0; i--)
        {
            if (inner.Converters[i] is NaToNullObjectConverterFactory)
            {
                inner.Converters.RemoveAt(i);
            }
        }

        return inner;
    }
    #endregion
}
