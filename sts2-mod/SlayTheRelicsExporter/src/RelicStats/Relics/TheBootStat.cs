// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class TheBootStat : DeltaModifierRelicStat<TheBoot>
{
    public override string RelicEntry => RelicStatIds.TheBoot;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Damage added: ";

    public override string ModifyMethodName => nameof(TheBoot.ModifyHpLostAfterOstyLate);
    public override string AfterModifyingMethodName => nameof(TheBoot.AfterModifyingHpLostAfterOsty);

    public override int ComputeDelta(decimal originalAmount, decimal modifiedResult) =>
        modifiedResult > originalAmount ? (int)(modifiedResult - originalAmount) : 0;
}
