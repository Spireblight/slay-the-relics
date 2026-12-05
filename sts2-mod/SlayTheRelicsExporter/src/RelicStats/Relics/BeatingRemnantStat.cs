// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class BeatingRemnantStat : DeltaModifierRelicStat<BeatingRemnant>
{
    public override string RelicEntry => RelicStatIds.BeatingRemnant;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Damage prevented: ";

    public override string ModifyMethodName => nameof(BeatingRemnant.ModifyHpLostAfterOsty);
    public override string AfterModifyingMethodName => nameof(BeatingRemnant.AfterModifyingHpLostAfterOsty);

    public override int ComputeDelta(decimal originalAmount, decimal modifiedResult)
    {
        decimal clamped = Math.Max(0m, modifiedResult);
        return originalAmount > clamped ? (int)(originalAmount - clamped) : 0;
    }
}
