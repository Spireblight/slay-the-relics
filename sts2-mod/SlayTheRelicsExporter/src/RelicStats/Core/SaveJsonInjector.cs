// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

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

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null;

            if (doc.RootElement.TryGetProperty(RunRelicStatsStore.JsonFieldName, out var statsEl))
            {
                return statsEl.Clone();
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}
