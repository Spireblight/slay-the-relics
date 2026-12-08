// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using SlayTheRelicsExporter.RelicStats.Core;
using SlayTheRelicsExporter.RelicStats.Framework;

namespace SlayTheRelicsExporter.RelicStats.Relics;

internal sealed class HeftyTabletStat : CardDeckAddRelicStat<HeftyTablet>
{
    public override string RelicEntry => RelicStatIds.HeftyTablet;

    protected override bool ShouldRecordCard(CardModel card) => card is not Injury;
}
