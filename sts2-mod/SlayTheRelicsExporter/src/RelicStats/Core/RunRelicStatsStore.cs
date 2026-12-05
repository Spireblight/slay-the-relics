// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SlayTheRelicsExporter.RelicStats.Core;

public sealed class RelicObtainInfo
{
    public int BattleObtained { get; set; }
    public int TurnObtained { get; set; }
}

public sealed class RelicStatRecord
{
    public int Amount { get; set; }
    public int SecondaryAmount { get; set; }
    public int[]? Buckets { get; set; }
    public WhiteBeastOddsTracker? WhiteBeast { get; set; }
    public List<string>? Cards { get; set; }

    public RelicStatRecord Clone() => new()
    {
        Amount = Amount,
        SecondaryAmount = SecondaryAmount,
        Buckets = Buckets != null ? (int[])Buckets.Clone() : null,
        WhiteBeast = WhiteBeast?.Clone(),
        Cards = Cards != null ? new List<string>(Cards) : null,
    };
}

public sealed class PlayerRelicStatsData
{
    public int BattleCount { get; set; }
    public int TurnCount { get; set; }
    public Dictionary<string, RelicObtainInfo> Obtain { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, RelicStatRecord> Relics { get; } = new(StringComparer.Ordinal);

    public RelicObtainInfo GetObtainInfo(string storageKey) =>
        Obtain.TryGetValue(storageKey, out var info) ? info : new RelicObtainInfo();

    public void RecordRelicObtained(string relicEntry)
    {
        string storageKey = RelicStatIds.GetStorageKey(relicEntry);
        if (!Obtain.ContainsKey(storageKey))
        {
            Obtain[storageKey] = new RelicObtainInfo
            {
                BattleObtained = BattleCount,
                TurnObtained = TurnCount,
            };
        }

        if (RelicStatIds.IsTracked(relicEntry) && !Relics.ContainsKey(storageKey))
        {
            Relics[storageKey] = new RelicStatRecord();
        }
    }

    public RelicStatRecord GetOrCreateRecord(string relicEntry)
    {
        string storageKey = RelicStatIds.GetStorageKey(relicEntry);
        if (!Relics.TryGetValue(storageKey, out var record))
        {
            record = new RelicStatRecord();
            Relics[storageKey] = record;
        }
        return record;
    }

    public PlayerRelicStatsData Clone()
    {
        var copy = new PlayerRelicStatsData
        {
            BattleCount = BattleCount,
            TurnCount = TurnCount,
        };
        foreach (var (key, info) in Obtain)
        {
            copy.Obtain[key] = new RelicObtainInfo
            {
                BattleObtained = info.BattleObtained,
                TurnObtained = info.TurnObtained,
            };
        }
        foreach (var (key, record) in Relics)
        {
            copy.Relics[key] = record.Clone();
        }
        return copy;
    }
}

public sealed class RunRelicStatsStore
{
    public const int SchemaVersion = 1;
    public const string JsonFieldName = "relic_stats";

    private readonly Dictionary<ulong, PlayerRelicStatsData> _players = new();

    public IReadOnlyDictionary<ulong, PlayerRelicStatsData> Players => _players;

    public void Clear() => _players.Clear();

    public PlayerRelicStatsData GetOrCreatePlayer(ulong netId)
    {
        if (!_players.TryGetValue(netId, out var data))
        {
            data = new PlayerRelicStatsData();
            _players[netId] = data;
        }
        return data;
    }

    public bool TryGetPlayer(ulong netId, out PlayerRelicStatsData? data) =>
        _players.TryGetValue(netId, out data);

    public void RecordRelicObtained(ulong netId, string relicEntry)
    {
        GetOrCreatePlayer(netId).RecordRelicObtained(relicEntry);
    }

    public void IncrementAmount(ulong netId, string relicEntry, int delta = 1)
    {
        if (delta == 0) return;
        GetOrCreatePlayer(netId).GetOrCreateRecord(relicEntry).Amount += delta;
    }

    public void SetMaxAmount(ulong netId, string relicEntry, int value)
    {
        var record = GetOrCreatePlayer(netId).GetOrCreateRecord(relicEntry);
        if (value > record.Amount)
        {
            record.Amount = value;
        }
    }

    public void IncrementSecondaryAmount(ulong netId, string relicEntry, int delta = 1)
    {
        if (delta == 0) return;
        GetOrCreatePlayer(netId).GetOrCreateRecord(relicEntry).SecondaryAmount += delta;
    }

    public void RecordSneckoDraw(ulong netId, string relicEntry, int newCost, int originalCost)
    {
        if (newCost < 0 || newCost > 3) return;
        var record = GetOrCreatePlayer(netId).GetOrCreateRecord(relicEntry);
        record.Buckets ??= new int[5];
        if (record.Buckets.Length < 5)
        {
            var resized = new int[5];
            Array.Copy(record.Buckets, resized, record.Buckets.Length);
            record.Buckets = resized;
        }
        record.Buckets[newCost] += 1;
        record.Buckets[4] += originalCost - newCost;
    }

    public void RecordOrbTrigger(ulong netId, string relicEntry, int orbBucketIndex)
    {
        var record = GetOrCreatePlayer(netId).GetOrCreateRecord(relicEntry);
        record.Buckets ??= new int[5];
        if (record.Buckets.Length < 5)
        {
            var resized = new int[5];
            Array.Copy(record.Buckets, resized, record.Buckets.Length);
            record.Buckets = resized;
        }
        record.Amount += 1;
        if (orbBucketIndex >= 0 && orbBucketIndex < 5)
        {
            record.Buckets[orbBucketIndex] += 1;
        }
    }

    public void SetCards(ulong netId, string relicEntry, IEnumerable<string> cardTitles)
    {
        var record = GetOrCreatePlayer(netId).GetOrCreateRecord(relicEntry);
        record.Cards = cardTitles.Where(c => !string.IsNullOrEmpty(c)).ToList();
    }

    public void AppendCards(ulong netId, string relicEntry, IEnumerable<string> cardTitles)
    {
        var added = cardTitles.Where(c => !string.IsNullOrEmpty(c)).ToList();
        if (added.Count == 0) return;

        var record = GetOrCreatePlayer(netId).GetOrCreateRecord(relicEntry);
        record.Cards ??= new List<string>();
        record.Cards.AddRange(added);
    }

    public WhiteBeastOddsTracker GetOrCreateWhiteBeastTracker(ulong netId)
    {
        var record = GetOrCreatePlayer(netId).GetOrCreateRecord(RelicStatIds.WhiteBeastStatue);
        record.WhiteBeast ??= new WhiteBeastOddsTracker();
        return record.WhiteBeast;
    }

    public RunRelicStatsStore Clone()
    {
        var copy = new RunRelicStatsStore();
        foreach (var (id, player) in _players)
        {
            copy._players[id] = player.Clone();
        }
        return copy;
    }

    public JsonObject ToJsonObject()
    {
        var playersObj = new JsonObject();
        foreach (var (netId, player) in _players.OrderBy(kv => kv.Key))
        {
            var obtainObj = new JsonObject();
            foreach (var (key, info) in player.Obtain.OrderBy(kv => kv.Key, StringComparer.Ordinal))
            {
                obtainObj[key] = new JsonObject
                {
                    ["battle"] = info.BattleObtained,
                    ["turn"] = info.TurnObtained,
                };
            }

            var relicsObj = new JsonObject();
            foreach (var (key, record) in player.Relics.OrderBy(kv => kv.Key, StringComparer.Ordinal))
            {
                var rObj = new JsonObject
                {
                    ["amount"] = record.Amount,
                };
                if (record.SecondaryAmount != 0)
                {
                    rObj["secondary"] = record.SecondaryAmount;
                }
                if (record.Buckets != null)
                {
                    var arr = new JsonArray();
                    foreach (int b in record.Buckets) arr.Add(b);
                    rObj["buckets"] = arr;
                }
                if (record.WhiteBeast != null)
                {
                    var chancesArr = new JsonArray();
                    foreach (double c in record.WhiteBeast.Chances) chancesArr.Add(c);
                    rObj["white_beast"] = new JsonObject
                    {
                        ["chances"] = chancesArr,
                        ["expected"] = record.WhiteBeast.ExpectedExtraPotions,
                        ["initialized"] = record.WhiteBeast.Initialized,
                    };
                }
                if (record.Cards != null)
                {
                    var cardsArr = new JsonArray();
                    foreach (string card in record.Cards) cardsArr.Add(card);
                    rObj["cards"] = cardsArr;
                }
                relicsObj[key] = rObj;
            }

            playersObj[netId.ToString(CultureInfo.InvariantCulture)] = new JsonObject
            {
                ["battle_count"] = player.BattleCount,
                ["turn_count"] = player.TurnCount,
                ["obtain"] = obtainObj,
                ["relics"] = relicsObj,
            };
        }

        return new JsonObject
        {
            ["version"] = SchemaVersion,
            ["players"] = playersObj,
        };
    }

    public static RunRelicStatsStore FromJsonElement(JsonElement root)
    {
        var store = new RunRelicStatsStore();
        if (root.ValueKind != JsonValueKind.Object)
            return store;

        if (!root.TryGetProperty("players", out var playersEl) || playersEl.ValueKind != JsonValueKind.Object)
            return store;

        foreach (var playerProp in playersEl.EnumerateObject())
        {
            if (!ulong.TryParse(playerProp.Name, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong netId))
                continue;
            if (playerProp.Value.ValueKind != JsonValueKind.Object)
                continue;

            var pData = store.GetOrCreatePlayer(netId);
            if (playerProp.Value.TryGetProperty("battle_count", out var bcEl) && bcEl.TryGetInt32(out int bc))
                pData.BattleCount = bc;
            if (playerProp.Value.TryGetProperty("turn_count", out var tcEl) && tcEl.TryGetInt32(out int tc))
                pData.TurnCount = tc;

            if (playerProp.Value.TryGetProperty("obtain", out var obtainEl) && obtainEl.ValueKind == JsonValueKind.Object)
            {
                foreach (var obProp in obtainEl.EnumerateObject())
                {
                    if (obProp.Value.ValueKind != JsonValueKind.Object) continue;
                    var info = new RelicObtainInfo();
                    if (obProp.Value.TryGetProperty("battle", out var bEl) && bEl.TryGetInt32(out int b))
                        info.BattleObtained = b;
                    if (obProp.Value.TryGetProperty("turn", out var tEl) && tEl.TryGetInt32(out int t))
                        info.TurnObtained = t;
                    pData.Obtain[obProp.Name] = info;
                }
            }

            if (playerProp.Value.TryGetProperty("relics", out var relicsEl) && relicsEl.ValueKind == JsonValueKind.Object)
            {
                foreach (var relProp in relicsEl.EnumerateObject())
                {
                    if (relProp.Value.ValueKind != JsonValueKind.Object) continue;
                    var record = new RelicStatRecord();
                    if (relProp.Value.TryGetProperty("amount", out var aEl) && aEl.TryGetInt32(out int a))
                        record.Amount = a;
                    if (relProp.Value.TryGetProperty("secondary", out var sEl) && sEl.TryGetInt32(out int s))
                        record.SecondaryAmount = s;
                    if (relProp.Value.TryGetProperty("buckets", out var bkEl) && bkEl.ValueKind == JsonValueKind.Array)
                    {
                        var list = new List<int>();
                        foreach (var item in bkEl.EnumerateArray())
                        {
                            list.Add(item.TryGetInt32(out int v) ? v : 0);
                        }
                        record.Buckets = list.ToArray();
                    }
                    if (relProp.Value.TryGetProperty("white_beast", out var wbEl) && wbEl.ValueKind == JsonValueKind.Object)
                    {
                        var chances = new double[WhiteBeastOddsTracker.BucketCount];
                        if (wbEl.TryGetProperty("chances", out var chEl) && chEl.ValueKind == JsonValueKind.Array)
                        {
                            int idx = 0;
                            foreach (var item in chEl.EnumerateArray())
                            {
                                if (idx >= chances.Length) break;
                                chances[idx++] = item.TryGetDouble(out double d) ? d : 0.0;
                            }
                        }
                        double expected = wbEl.TryGetProperty("expected", out var exEl) && exEl.TryGetDouble(out double ex) ? ex : 0.0;
                        bool initialized = wbEl.TryGetProperty("initialized", out var inEl) && inEl.ValueKind == JsonValueKind.True;
                        record.WhiteBeast = new WhiteBeastOddsTracker(chances, expected, initialized);
                    }
                    if (relProp.Value.TryGetProperty("cards", out var cardsEl) && cardsEl.ValueKind == JsonValueKind.Array)
                    {
                        record.Cards = new List<string>();
                        foreach (var item in cardsEl.EnumerateArray())
                        {
                            if (item.ValueKind == JsonValueKind.String)
                            {
                                var val = item.GetString();
                                if (!string.IsNullOrEmpty(val)) record.Cards.Add(val);
                            }
                        }
                    }
                    pData.Relics[relProp.Name] = record;
                }
            }
        }

        return store;
    }
}
