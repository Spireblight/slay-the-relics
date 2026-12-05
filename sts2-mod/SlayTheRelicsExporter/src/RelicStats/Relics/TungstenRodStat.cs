// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class TungstenRodStat : DeltaModifierRelicStat<TungstenRod>
{
    public override string RelicEntry => RelicStatIds.TungstenRod;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Damage prevented: ";

    public override string ModifyMethodName => nameof(TungstenRod.ModifyHpLostAfterOsty);
    public override string AfterModifyingMethodName => nameof(TungstenRod.AfterModifyingHpLostAfterOsty);

    public override int ComputeDelta(decimal originalAmount, decimal modifiedResult) =>
        originalAmount > modifiedResult ? (int)(originalAmount - modifiedResult) : 0;
}
