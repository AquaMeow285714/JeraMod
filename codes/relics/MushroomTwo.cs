using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace AquaIroncladMod;

public sealed class MushroomTwo : MyCharacterRelic
{
    public MushroomTwo() : base("mushroom_two")
    {
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal originalPrice)
    {
        if (base.Owner == null)
            return originalPrice;

        if (player != base.Owner)
            return originalPrice;

        if (!LocalContext.IsMe(base.Owner))
            return originalPrice;

        if (entry is not MerchantCardRemovalEntry)
            return originalPrice;

        FileLogger.Write("[MushroomTwo] Set card removal price to 25");

        return 25m;
    }
}