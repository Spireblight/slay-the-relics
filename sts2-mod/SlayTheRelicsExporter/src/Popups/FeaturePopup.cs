using System;
using System.Collections.Generic;

namespace SlayTheRelicsExporter.Popups;

public static class FeaturePopupIds
{
    public const string BuiltInRelicStats = "built_in_relic_stats";
}

public sealed record FeaturePopupDefinition(
    string Id,
    string Title,
    string Body,
    Action<Config>? OnAccepted = null,
    Action<Config>? OnDeclined = null);

public sealed class FeaturePopupQueue
{
    private readonly List<FeaturePopupDefinition> _definitions = new();

    public IReadOnlyList<FeaturePopupDefinition> Definitions => _definitions;

    public static FeaturePopupQueue CreateDefault()
    {
        var queue = new FeaturePopupQueue();
        queue.Register(new FeaturePopupDefinition(
            Id: FeaturePopupIds.BuiltInRelicStats,
            Title: "Slay the Relics",
            Body: "Slay the Relics now has built-in relic stats, enable?\n\n(You can always change the setting in the mod settings menu)",
            OnAccepted: config => config.EnableRelicStats = true,
            OnDeclined: config => config.EnableRelicStats = false));
        return queue;
    }

    public void Register(FeaturePopupDefinition definition)
    {
        if (string.IsNullOrEmpty(definition.Id))
            throw new ArgumentException("Popup id cannot be empty.", nameof(definition));

        for (int i = 0; i < _definitions.Count; i++)
        {
            if (string.Equals(_definitions[i].Id, definition.Id, StringComparison.Ordinal))
                throw new ArgumentException($"Duplicate popup id: {definition.Id}", nameof(definition));
        }

        _definitions.Add(definition);
    }

    public FeaturePopupDefinition? GetNextUnseen(Config? config)
    {
        if (config == null)
            return null;

        for (int i = 0; i < _definitions.Count; i++)
        {
            var def = _definitions[i];
            if (!config.HasSeenPopup(def.Id))
                return def;
        }

        return null;
    }

    public void Resolve(Config config, FeaturePopupDefinition definition, bool accepted)
    {
        if (accepted)
            definition.OnAccepted?.Invoke(config);
        else
            definition.OnDeclined?.Invoke(config);

        config.MarkPopupSeen(definition.Id);
        config.Save();
    }
}
