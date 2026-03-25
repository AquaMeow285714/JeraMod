using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models;


namespace AquaIroncladMod;

public sealed class AquaEggplantFive : MyCharacterRelic
{
    private const string TurnsKey = "Turns";

    public AquaEggplantFive() : base("aqua_eggplant_five")
    {
        FileLogger.Write("===== AquaEggplantFive ctor =====");
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        new List<DynamicVar>
        {
            new EnergyVar(1),
            new DynamicVar("Turns", 3m)
        };

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        new List<IHoverTip>
        {
            HoverTipFactory.ForEnergy(this)
        };

    public override bool ShowCounter => DisplayAmount > 0;

    public override int DisplayAmount
    {
        get
        {
            if (!CombatManager.Instance.IsInProgress)
                return -1;

            if (base.IsCanonical)
                return -1;

            if (Cooldown <= 0)
                return -1;

            return Cooldown;
        }
    }

    private int Cooldown
    {
        get => _cooldown;
        set
        {
            base.AssertMutable();
            _cooldown = value;
            base.InvokeDisplayAmountChanged();
        }
    }

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != base.Owner)
            return amount;

        if (Cooldown > 0)
            return amount;

        return amount + base.DynamicVars.Energy.IntValue;
    }

    public override Task AfterObtained()
    {
        Cooldown = 0;
        base.Status = RelicStatus.Active;
        FileLogger.Write("[AquaEggplantFive] AfterObtained");
        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        Cooldown = 0;
        base.Status = RelicStatus.Active;
        FileLogger.Write("[AquaEggplantFive] BeforeCombatStart");
        return Task.CompletedTask;
    }

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (base.Owner == null)
            return Task.CompletedTask;

        if (target != base.Owner.Creature)
            return Task.CompletedTask;

        if (result.UnblockedDamage <= 0)
            return Task.CompletedTask;

        if (props.HasFlag(ValueProp.Unblockable))
            return Task.CompletedTask;

        // 已经在休眠中，就不重置回合数
        if (Cooldown > 0)
        {
            FileLogger.Write("[AquaEggplantFive] Took damage but already sleeping, ignore");
            return Task.CompletedTask;
        }

        Cooldown = base.DynamicVars[TurnsKey].IntValue;
        base.Status = RelicStatus.Disabled;

        FileLogger.Write("[AquaEggplantFive] Took damage -> sleep for " + Cooldown + " turns");
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
{
    if (base.Owner == null)
        return;

    if (side != base.Owner.Creature.Side)
        return;

    if (Cooldown > 0)
    {
        int before = Cooldown;
        Cooldown--;

        FileLogger.Write("[AquaEggplantFive] Sleeping: " + before + " -> " + Cooldown);

        if (Cooldown <= 0)
        {
            base.Status = RelicStatus.Active;
            base.InvokeDisplayAmountChanged();
            base.Flash();

            FileLogger.Write("[AquaEggplantFive] Woke up");
            FileLogger.Write("[AquaEggplantFive] Grant 1 energy immediately on wake");

            await PlayerCmd.GainEnergy(1m, base.Owner);
        }

        return;
    }
}

    public override Task AfterCombatEnd(CombatRoom _)
    {
        base.Status = RelicStatus.Normal;
        Cooldown = 0;
        base.InvokeDisplayAmountChanged();
        FileLogger.Write("[AquaEggplantFive] AfterCombatEnd reset");
        return Task.CompletedTask;
    }

    private int _cooldown;

}