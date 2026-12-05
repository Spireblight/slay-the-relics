// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;

namespace SlayTheRelicsExporter.RelicStats.Core;

public static class HandDrawAttributor
{
    public static Dictionary<string, int> AttributeExtraDraw(
        int baseDraw,
        IReadOnlyList<(string Key, int Delta)> modifiers,
        int actualDrawn)
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        if (modifiers.Count == 0 || actualDrawn <= 0)
            return result;

        int effectiveBase = baseDraw;
        foreach (var (_, delta) in modifiers)
        {
            if (delta < 0)
            {
                effectiveBase = Math.Max(0, effectiveBase + delta);
            }
        }

        int remainingExtra = Math.Max(0, actualDrawn - effectiveBase);
        if (remainingExtra <= 0)
            return result;

        foreach (var (key, delta) in modifiers)
        {
            if (delta <= 0)
                continue;

            int granted = Math.Min(delta, remainingExtra);
            if (granted <= 0)
                continue;

            remainingExtra -= granted;
            if (key == RelicStatIds.BagOfPreparation ||
                key == RelicStatIds.RingOfTheSnake ||
                key == RelicStatIds.RingOfTheDrake ||
                key == RelicStatIds.PaelsBlood ||
                key == RelicStatIds.Pendulum ||
                key == RelicStatIds.PollinousCore ||
                key == RelicStatIds.Pocketwatch)
            {
                result[key] = result.GetValueOrDefault(key) + granted;
            }

            if (remainingExtra == 0)
                break;
        }

        return result;
    }
}
