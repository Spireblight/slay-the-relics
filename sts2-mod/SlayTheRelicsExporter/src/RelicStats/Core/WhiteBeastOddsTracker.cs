// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;

namespace SlayTheRelicsExporter.RelicStats.Core;

public sealed class WhiteBeastOddsTracker
{
    public const int BucketCount = 11;
    public const double EliteDropBonus = 0.125; // PotionRewardOdds.eliteBonus (0.25) * 0.5
    private const int DefaultInitialBucket = 4; // 0.4 base potion reward odds

    public double[] Chances { get; private set; } = CreateDefaultChances();
    public double ExpectedExtraPotions { get; set; }
    public bool Initialized { get; private set; }

    public WhiteBeastOddsTracker()
    {
    }

    public WhiteBeastOddsTracker(double[] chances, double expectedExtraPotions, bool initialized)
    {
        if (chances.Length == BucketCount)
        {
            Chances = (double[])chances.Clone();
        }
        ExpectedExtraPotions = expectedExtraPotions;
        Initialized = initialized;
    }

    private static double[] CreateDefaultChances()
    {
        var arr = new double[BucketCount];
        arr[DefaultInitialBucket] = 1.0;
        return arr;
    }

    public void CaptureInitial(float currentValue)
    {
        if (Initialized)
            return;

        int bucket = Math.Clamp((int)Math.Round(currentValue * 10f), 0, BucketCount - 1);
        var arr = new double[BucketCount];
        arr[bucket] = 1.0;
        Chances = arr;
        Initialized = true;
    }

    public void RecordCombatRoll(bool isElite, bool hasWhiteBeast)
    {
        if (!Initialized)
        {
            // Default starting odds when obtained/initialized without an explicit capture.
            Initialized = true;
        }

        double eliteBonus = isElite ? EliteDropBonus : 0.0;
        double expectedDrop = 0.0;
        var next = new double[BucketCount];

        for (int i = 0; i < BucketCount; i++)
        {
            double pDrop = Math.Clamp(i * 0.1 + eliteBonus, 0.0, 1.0);
            expectedDrop += Chances[i] * pDrop;

            int downBucket = Math.Max(0, i - 1);
            int upBucket = Math.Min(BucketCount - 1, i + 1);
            next[downBucket] += Chances[i] * pDrop;
            next[upBucket] += Chances[i] * (1.0 - pDrop);
        }

        if (hasWhiteBeast)
        {
            ExpectedExtraPotions += 1.0 - expectedDrop;
        }

        Chances = next;
    }

    public WhiteBeastOddsTracker Clone() =>
        new(Chances, ExpectedExtraPotions, Initialized);
}
