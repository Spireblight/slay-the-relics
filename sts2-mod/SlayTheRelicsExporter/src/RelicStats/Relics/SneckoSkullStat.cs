// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class SneckoSkullStat : DeltaModifierRelicStat<SneckoSkull>
{
    public override string RelicEntry => RelicStatIds.SneckoSkull;
    public override RelicStatKind Kind => RelicStatKind.CombatExtendedInt;
    public override string Label => "Poison applied: ";

    public override string ModifyMethodName => nameof(SneckoSkull.ModifyPowerAmountGivenAdditive);
    public override string AfterModifyingMethodName => nameof(SneckoSkull.AfterModifyingPowerAmountGiven);

    public override int ComputeDelta(decimal originalAmount, decimal modifiedResult) =>
        modifiedResult > 0m ? (int)modifiedResult : 0;
}
