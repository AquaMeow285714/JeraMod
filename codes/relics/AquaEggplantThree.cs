using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace AquaIroncladMod;

public sealed class AquaEggplantThree : MyCharacterRelic
{
    public AquaEggplantThree() : base("aqua_eggplant_three")
    {
        FileLogger.Write("===== AquaEggplantThree ctor =====");
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        new List<IHoverTip>
        {
            HoverTipFactory.Static(StaticHoverTip.Transform, Array.Empty<DynamicVar>())
        };

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        FileLogger.Write("===== AquaEggplantThree.TryModifyRestSiteOptions ===== owner? " + (base.Owner != null));

        if (player != base.Owner)
            return false;

        FileLogger.Write("===== Adding AquaStargazeRestSiteOption =====");
        options.Add(new AquaStargazeRestSiteOption(player));
        return true;
    }
}