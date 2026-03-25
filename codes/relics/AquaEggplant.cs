using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;

namespace AquaIroncladMod;

/// <summary>
/// Aqua的茄子：获得该遗物后，立刻获得一瓶点金药水。
/// </summary>
public sealed class AquaEggplant : MyCharacterRelic
{
    public AquaEggplant() : base("aqua_eggplant") { }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPotion<AlchemyGoldPotion>()];

    public override async Task AfterObtained()
    {
        if (Owner == null)
            return;

        await PotionCmd.TryToProcure<AlchemyGoldPotion>(Owner);
    }
}