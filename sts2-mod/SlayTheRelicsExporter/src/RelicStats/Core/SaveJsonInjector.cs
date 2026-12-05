// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SlayTheRelicsExporter.RelicStats.Core;

public static class SaveJsonInjector
{
    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true,
    };

    private static readonly byte[] RelicStatsPropertyNameUtf8 =
        Encoding.UTF8.GetBytes(RunRelicStatsStore.JsonFieldName);

    private static readonly byte[] RelicStatsKeyTokenUtf8 =
        Encoding.UTF8.GetBytes($"\"{RunRelicStatsStore.JsonFieldName}\"");

    public static string InjectRelicStats(string json, JsonObject relicStatsNode)
    {
        if (string.IsNullOrWhiteSpace(json))
            return json;

        try
        {
            var root = JsonNode.Parse(json);
            if (root is not JsonObject obj)
                return json;

            obj[RunRelicStatsStore.JsonFieldName] = relicStatsNode;
            return obj.ToJsonString(WriteOptions);
        }
        catch
        {
            return json;
        }
    }

    public static JsonElement? ExtractRelicStats(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        if (!json.Contains($"\"{RunRelicStatsStore.JsonFieldName}\"", StringComparison.Ordinal))
            return null;

        return ExtractRelicStats(Encoding.UTF8.GetBytes(json));
    }

    public static JsonElement? ExtractRelicStats(ReadOnlySpan<byte> utf8Json)
    {
        if (utf8Json.IsEmpty || utf8Json.IndexOf(RelicStatsKeyTokenUtf8) < 0)
            return null;

        if (utf8Json.Length >= 3 &&
            utf8Json[0] == 0xEF &&
            utf8Json[1] == 0xBB &&
            utf8Json[2] == 0xBF)
        {
            utf8Json = utf8Json.Slice(3);
        }

        try
        {
            var reader = new Utf8JsonReader(utf8Json, new JsonReaderOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
            });

            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
                return null;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                    return null;

                if (reader.TokenType != JsonTokenType.PropertyName)
                    continue;

                bool isTarget = reader.ValueTextEquals(RelicStatsPropertyNameUtf8);
                if (!reader.Read())
                    return null;

                if (isTarget)
                {
                    using var doc = JsonDocument.ParseValue(ref reader);
                    return doc.RootElement.Clone();
                }

                reader.Skip();
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}
