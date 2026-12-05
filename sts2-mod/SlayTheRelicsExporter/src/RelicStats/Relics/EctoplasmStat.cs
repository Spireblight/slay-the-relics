// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class EctoplasmStat : DeltaModifierRelicStat<Ectoplasm>
{
    public override string RelicEntry => RelicStatIds.Ectoplasm;
    public override RelicStatKind Kind => RelicStatKind.SingleInt;
    public override string Label => "Gold lost: ";

    public override string ModifyMethodName => nameof(Ectoplasm.ModifyGoldGained);
    public override string AfterModifyingMethodName => nameof(Ectoplasm.AfterModifyingGoldGained);

    public override int ComputeDelta(decimal originalAmount, decimal modifiedResult) =>
        originalAmount > modifiedResult ? (int)(originalAmount - modifiedResult) : 0;
}
