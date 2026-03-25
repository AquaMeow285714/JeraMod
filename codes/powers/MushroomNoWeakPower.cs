using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace AquaIroncladMod;

public sealed class MushroomNoWeakPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => true;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await RemoveIfPresent();
    }

    public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
    {
        if (base.Owner == null)
            return;

        if (side != base.Owner.Side)
            return;

        await RemoveIfPresent();
    }

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        await RemoveIfPresent();
    }

    private async Task RemoveIfPresent()
    {
        if (base.Owner == null)
            return;

        if (base.Owner.HasPower<WeakPower>())
        {
            FileLogger.Write("[MushroomNoWeakPower] Removing Weak");
            await PowerCmd.Remove<WeakPower>(base.Owner);
        }
    }
}