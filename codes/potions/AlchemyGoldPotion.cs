using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

/// <summary>
/// 点金药水：将当前金币翻倍。
/// 例如当前 120 金币，使用后变成 240。
/// </summary>
public sealed class AlchemyGoldPotion : PotionModel
{
    public override PotionRarity Rarity => PotionRarity.Common;

    public override PotionUsage Usage => PotionUsage.AnyTime;


    public override TargetType TargetType => TargetType.None;

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (Owner == null)
            return Task.CompletedTask;

        int currentGold = Owner.Gold;

        if (currentGold <= 0)
            return Task.CompletedTask;

        long doubled = (long)currentGold * 2L;
        Owner.Gold = doubled > int.MaxValue ? int.MaxValue : (int)doubled;

        return Task.CompletedTask;
    }
}