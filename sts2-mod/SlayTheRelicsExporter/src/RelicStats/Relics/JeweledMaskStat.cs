// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class JeweledMaskStat : RelicStatTracker<JeweledMask>
{
    public override string RelicEntry => RelicStatIds.JeweledMask;
    public override RelicStatKind Kind => RelicStatKind.MummifiedHand;
    public override string Label => "Energy discounted: ";
    public override string? ScopedHookMethod => nameof(JeweledMask.BeforeHandDraw);

    public override void OnCardMadeFree(Player owner, AbstractModel sourceModel, CardModel card, int energySaved, int starsSaved, RunRelicStatsStore store)
    {
        if (energySaved > 0)
        {
            store.IncrementAmount(owner.NetId, StorageKey, energySaved);
        }
        if (starsSaved > 0)
        {
            store.IncrementSecondaryAmount(owner.NetId, StorageKey, starsSaved);
        }
    }
}
