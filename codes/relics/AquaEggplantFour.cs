using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace AquaIroncladMod;

public sealed class AquaEggplantFour : MyCharacterRelic
{
    public AquaEggplantFour() : base("aqua_eggplant_four")
    {
        FileLogger.Write("===== AquaEggplantFour ctor =====");
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    [SavedProperty]
    public bool TookDamageThisCombat
    {
        get => _tookDamageThisCombat;
        set
        {
            base.AssertMutable();
            _tookDamageThisCombat = value;
        }
    }

    [SavedProperty]
    public bool HasEnteredCombatSinceObtained
    {
        get => _hasEnteredCombatSinceObtained;
        set
        {
            base.AssertMutable();
            _hasEnteredCombatSinceObtained = value;
        }
    }

    public override Task AfterObtained()
    {
        HasEnteredCombatSinceObtained = false;
        TookDamageThisCombat = false;
        FileLogger.Write("[AquaEggplantFour] AfterObtained -> disabled until first combat room entered");
        return Task.CompletedTask;
    }

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        TookDamageThisCombat = false;

        bool isCombatRoom =
            room.RoomType == RoomType.Monster ||
            room.RoomType == RoomType.Elite ||
            room.RoomType == RoomType.Boss;

        if (isCombatRoom)
        {
            HasEnteredCombatSinceObtained = true;
        }

        FileLogger.Write(
            "[AquaEggplantFour] AfterRoomEntered roomType=" + room.RoomType +
            " hasEnteredCombatSinceObtained=" + HasEnteredCombatSinceObtained
        );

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

        if (!HasEnteredCombatSinceObtained)
            return Task.CompletedTask;

        if (target != base.Owner.Creature)
            return Task.CompletedTask;

        if (result.UnblockedDamage <= 0)
            return Task.CompletedTask;

        if (props.HasFlag(ValueProp.Unblockable))
            return Task.CompletedTask;

        TookDamageThisCombat = true;
        FileLogger.Write("[AquaEggplantFour] TookDamageThisCombat = true");
        return Task.CompletedTask;
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (base.Owner == null)
            return false;

        if (player != base.Owner)
            return false;

        // 防止 Neow / Event / 初始流程误触发
        if (!HasEnteredCombatSinceObtained)
        {
            FileLogger.Write("[AquaEggplantFour] Skip rewards: has not entered a combat room since obtained");
            return false;
        }

        if (room == null)
        {
            FileLogger.Write("[AquaEggplantFour] Skip rewards: room == null");
            return false;
        }

        if (room.RoomType != RoomType.Monster &&
            room.RoomType != RoomType.Elite &&
            room.RoomType != RoomType.Boss)
        {
            FileLogger.Write("[AquaEggplantFour] Skip rewards: roomType=" + room.RoomType);
            return false;
        }

        if (TookDamageThisCombat)
        {
            FileLogger.Write("[AquaEggplantFour] Skip rewards: took damage");
            return false;
        }

        rewards.Add(new RelicReward(player));
        FileLogger.Write("[AquaEggplantFour] Added extra relic reward");
        return true;
    }

    private bool _tookDamageThisCombat;
    private bool _hasEnteredCombatSinceObtained;
}