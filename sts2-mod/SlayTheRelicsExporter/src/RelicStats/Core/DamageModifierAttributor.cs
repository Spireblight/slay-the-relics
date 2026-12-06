// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;

namespace SlayTheRelicsExporter.RelicStats.Core;

public static class DamageModifierAttributor
{
    public static int ComputeFinalDamage(decimal baseWithAdditive, decimal totalMultiplier, decimal? damageCap)
    {
        decimal value = baseWithAdditive * totalMultiplier;
        if (damageCap.HasValue && value > damageCap.Value)
        {
            value = damageCap.Value;
        }
        return value > 0m ? (int)Math.Floor(value) : 0;
    }

    public static int ComputeAdditiveAdded(decimal baseWithAdditive, decimal additiveDelta, decimal totalMultiplier, decimal? damageCap)
    {
        if (additiveDelta <= 0m) return 0;
        int withRelic = ComputeFinalDamage(baseWithAdditive, totalMultiplier, damageCap);
        int withoutRelic = ComputeFinalDamage(baseWithAdditive - additiveDelta, totalMultiplier, damageCap);
        return Math.Max(0, withRelic - withoutRelic);
    }

    public static int ComputeMultiplicativeAdded(
        decimal baseWithAdditive,
        decimal multiplierWith,
        decimal multiplierWithout,
        decimal otherMultipliers,
        decimal? damageCap)
    {
        int withRelic = ComputeFinalDamage(baseWithAdditive, otherMultipliers * multiplierWith, damageCap);
        int withoutRelic = ComputeFinalDamage(baseWithAdditive, otherMultipliers * multiplierWithout, damageCap);
        return Math.Max(0, withRelic - withoutRelic);
    }

    public static int ComputeMultiplicativePrevented(
        decimal baseWithAdditive,
        decimal multiplierWith,
        decimal multiplierWithout,
        decimal otherMultipliers,
        decimal? damageCap)
    {
        int withRelic = ComputeFinalDamage(baseWithAdditive, otherMultipliers * multiplierWith, damageCap);
        int withoutRelic = ComputeFinalDamage(baseWithAdditive, otherMultipliers * multiplierWithout, damageCap);
        return Math.Max(0, withoutRelic - withRelic);
    }
}
